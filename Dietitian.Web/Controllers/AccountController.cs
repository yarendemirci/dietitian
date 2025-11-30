using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Dietitian.Web.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly string _apiBaseUrl;

        // Web defaults: camelCase + case-insensitive
        private static readonly JsonSerializerOptions _jsonOpts =
            new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

        public AccountController(IHttpClientFactory httpFactory, IConfiguration cfg)
        {
            _httpFactory = httpFactory;
            _apiBaseUrl = cfg["ApiBaseUrl"]
                          ?? throw new InvalidOperationException("ApiBaseUrl Web/appsettings.json'da tanımlı olmalı.");
        }

        // ----------------- LOGIN -----------------
        [HttpGet]
        public IActionResult Login(string? role = null)
        {
            ViewBag.Role = NormalizeRole(role);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string? role = null)
        {
            var roleInt = NormalizeRole(role);
            ViewBag.Role = roleInt;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["LoginError"] = "E-posta ve şifre zorunludur.";
                return View();
            }

            var client = _httpFactory.CreateClient();
            client.BaseAddress = new Uri(_apiBaseUrl, UriKind.Absolute);

            var url = new Uri(client.BaseAddress!, "api/Auth/login");
            var payload = JsonSerializer.Serialize(new { Email = email, Password = password }, _jsonOpts);

            var resp = await client.PostAsync(url, new StringContent(payload, Encoding.UTF8, "application/json"));
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                TempData["LoginError"] = $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase} - {ReadProblemOrText(body)}";
                return View();
            }

            using var doc = JsonDocument.Parse(body);
            string? token = null; string? redirect = null; var apiRole = roleInt;

            if (doc.RootElement.TryGetProperty("token", out var tk)) token = tk.GetString();
            if (doc.RootElement.TryGetProperty("redirect", out var rd)) redirect = rd.GetString();
            if (doc.RootElement.TryGetProperty("user", out var u) && u.TryGetProperty("role", out var ur))
                apiRole = ParseApiRole(ur, roleInt);

            if (!string.IsNullOrEmpty(token))
            {
                Response.Cookies.Append("jwt", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddHours(8)
                });
                HttpContext.Session.SetInt32("UserRole", apiRole);

                // Cookie auth ile sign-in (web tarafında [Authorize] çalışsın)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, email),
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Role, apiRole == 1 ? "Dietitian" : "User")
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });
            }

            redirect ??= ResolveRedirectByRole(apiRole);
            return Redirect(redirect ?? "/");
        }

        // ----------------- REGISTER -----------------
        [HttpGet]
        public IActionResult Register(string? role = null)
        {
            ViewBag.Role = NormalizeRole(role);
            return View();
        }

        // View'daki alan adlarıyla birebir eşleşir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string fullName,
            string email,
            string password,
            DateTime? dateOfBirth,
            string phoneNumber,
            int gender,       // enum int
            int role,         // 0=User, 1=Dietitian
            int? heightCm,
            decimal? currentWeightKg,
            decimal? targetWeightKg
        )
        {
            var isDietitian = role == 1;
            ViewBag.Role = role;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                dateOfBirth is null ||
                string.IsNullOrWhiteSpace(phoneNumber))
            {
                TempData["RegError"] = "Ad Soyad, E-posta, Şifre, Doğum Tarihi ve Telefon zorunludur.";
                return View();
            }

            var client = _httpFactory.CreateClient();
            client.BaseAddress = new Uri(_apiBaseUrl, UriKind.Absolute);

            // API iki ayrı uç kullanıyorsa:
            var endpoint = isDietitian ? "api/Auth/register/dietitian" : "api/Auth/register/user";
            var url = new Uri(client.BaseAddress!, endpoint);

            object payloadObj = isDietitian
                ? new
                {
                    FullName = fullName,
                    Email = email,
                    Password = password,
                    Role = 1,
                    DateOfBirth = dateOfBirth,
                    PhoneNumber = phoneNumber,
                    Gender = gender
                }
                : new
                {
                    FullName = fullName,
                    Email = email,
                    Password = password,
                    Role = 0,
                    DateOfBirth = dateOfBirth,
                    PhoneNumber = phoneNumber,
                    Gender = gender,
                    HeightCm = heightCm,
                    TargetWeightKg = targetWeightKg,
                    CurrentWeightKg = currentWeightKg
                };

            var json = JsonSerializer.Serialize(payloadObj, _jsonOpts);
            var resp = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                TempData["RegError"] = $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase} - {ReadProblemOrText(body)}";
                return View();
            }

            using var doc = JsonDocument.Parse(body);
            string? token = null; string? redirect = null; var apiRole = role;

            if (doc.RootElement.TryGetProperty("token", out var tk)) token = tk.GetString();
            if (doc.RootElement.TryGetProperty("redirect", out var rd)) redirect = rd.GetString();
            if (doc.RootElement.TryGetProperty("user", out var u) && u.TryGetProperty("role", out var ur))
                apiRole = ParseApiRole(ur, role);

            if (!string.IsNullOrWhiteSpace(token))
            {
                Response.Cookies.Append("jwt", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddHours(8)
                });
            }

            HttpContext.Session.SetInt32("UserRole", apiRole);
            redirect ??= ResolveRedirectByRole(apiRole);
            return Redirect(redirect ?? "/");
        }

        // ----------------- FORGOT PASSWORD -----------------
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["ForgotError"] = "E-posta zorunludur.";
                return View();
            }

            var client = _httpFactory.CreateClient();
            client.BaseAddress = new Uri(_apiBaseUrl, UriKind.Absolute);

            var url = new Uri(client.BaseAddress!, "api/Auth/forgot-password");
            var payload = JsonSerializer.Serialize(new { Email = email }, _jsonOpts);

            var resp = await client.PostAsync(url, new StringContent(payload, Encoding.UTF8, "application/json"));
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                TempData["ForgotError"] = $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase} - {ReadProblemOrText(body)}";
                return View();
            }

            TempData["LoginError"] = "Eğer bu e-posta ile kayıtlı bir hesap varsa, şifre sıfırlama linki gönderildi.";
            return RedirectToAction(nameof(Login));
        }

        // ----------------- RESET PASSWORD -----------------
        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return BadRequest("Geçersiz token.");

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(newPassword))
            {
                TempData["ResetError"] = "Bilgiler eksik.";
                ViewBag.Token = token;
                return View();
            }

            var client = _httpFactory.CreateClient();
            client.BaseAddress = new Uri(_apiBaseUrl, UriKind.Absolute);

            var url = new Uri(client.BaseAddress!, "api/Auth/reset-password");
            var payload = JsonSerializer.Serialize(new { Token = token, NewPassword = newPassword }, _jsonOpts);

            var resp = await client.PostAsync(url, new StringContent(payload, Encoding.UTF8, "application/json"));
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                TempData["ResetError"] = $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase} - {ReadProblemOrText(body)}";
                ViewBag.Token = token;
                return View();
            }

            TempData["LoginError"] = "Şifreniz güncellendi. Yeni şifrenizle giriş yapabilirsiniz.";
            return RedirectToAction(nameof(Login));
        }

        // ----------------- LOGOUT -----------------
        public async Task<IActionResult> Logout()
        {
            Response.Cookies.Delete("jwt");
            HttpContext.Session.Remove("UserRole");
            HttpContext.Session.Remove("auth_token");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        // ----------------- HELPERS -----------------
        private static int NormalizeRole(string? role)
        {
            if (string.IsNullOrWhiteSpace(role)) return 0; // default User
            var r = role.Trim().ToLowerInvariant();
            if (r == "1" || r == "dietitian") return 1;
            if (r == "0" || r == "user") return 0;
            return 0;
        }

        private static int ParseApiRole(JsonElement roleElement, int fallback)
        {
            if (roleElement.ValueKind == JsonValueKind.Number && roleElement.TryGetInt32(out var n))
                return n == 1 ? 1 : 0;

            if (roleElement.ValueKind == JsonValueKind.String)
            {
                var s = roleElement.GetString();
                if (int.TryParse(s, out var n2)) return n2 == 1 ? 1 : 0;
                var t = (s ?? "").Trim().ToLowerInvariant();
                if (t == "dietitian") return 1;
                if (t == "user") return 0;
            }
            return fallback;
        }

        private static string ResolveRedirectByRole(int role)
            => role == 1 ? "/Dietitian" : "/User";

        private static string ReadProblemOrText(string body)
        {
            try
            {
                using var d = JsonDocument.Parse(body);
                if (d.RootElement.TryGetProperty("title", out var t)) return t.GetString() ?? body;
                if (d.RootElement.TryGetProperty("detail", out var dt)) return dt.GetString() ?? body;
                if (d.RootElement.TryGetProperty("message", out var m)) return m.GetString() ?? body;
            }
            catch { /* düz text olabilir */ }
            return body;
        }
    }
}
