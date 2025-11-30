using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Dietitian.Domain.DTO; // LoginDto, UserRegisterDto, DietitianRegisterDto, UserDto

namespace Dietitian.Web.Service
{
    public interface IAuthApi
    {
        Task<(AuthResult? Ok, string? Error)> LoginAsync(LoginDto req, CancellationToken ct = default);

        Task<(AuthResult? Ok, string? Error)> RegisterUserAsync(UserRegisterDto req, CancellationToken ct = default);
        Task<(AuthResult? Ok, string? Error)> RegisterDietitianAsync(DietitianRegisterDto req, CancellationToken ct = default);

        Task<(AuthResult? Ok, string? Error)> RegisterAsync(object req, bool isDietitian, CancellationToken ct = default);
    }

    public class AuthApi : IAuthApi
    {
        private readonly HttpClient _http;

        // Web default + case-insensitive okuma
        private static readonly JsonSerializerOptions _json =
            new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

        public AuthApi(HttpClient http) => _http = http;

        public Task<(AuthResult? Ok, string? Error)> RegisterAsync(object req, bool isDietitian, CancellationToken ct = default)
            => isDietitian
                ? RegisterDietitianAsync((DietitianRegisterDto)req, ct)
                : RegisterUserAsync((UserRegisterDto)req, ct);

        public Task<(AuthResult? Ok, string? Error)> LoginAsync(LoginDto req, CancellationToken ct = default)
            => PostAndReadAsync<LoginDto, AuthResult>("api/Auth/login", req, ct);

        public Task<(AuthResult? Ok, string? Error)> RegisterUserAsync(UserRegisterDto req, CancellationToken ct = default)
            => PostAndReadAsync<UserRegisterDto, AuthResult>("api/Auth/register/user", req, ct);

        public Task<(AuthResult? Ok, string? Error)> RegisterDietitianAsync(DietitianRegisterDto req, CancellationToken ct = default)
            => PostAndReadAsync<DietitianRegisterDto, AuthResult>("api/Auth/register/dietitian", req, ct);

        private async Task<(TRes? Ok, string? Error)> PostAndReadAsync<TReq, TRes>(string url, TReq body, CancellationToken ct)
        {
            using var resp = await _http.PostAsJsonAsync(url, body, _json, ct).ConfigureAwait(false);

            // Başarılıysa JSON de/serialize et
            if (resp.IsSuccessStatusCode)
            {
                try
                {
                    var ok = await resp.Content.ReadFromJsonAsync<TRes>(_json, ct).ConfigureAwait(false);
                    return (ok, null);
                }
                catch (JsonException jx)
                {
                    // JSON beklenmiyorsa düz text dönebilir
                    var txt = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                    return (default, $"JSON parse error: {jx.Message}. Body: {txt}");
                }
            }

            // Hata: gövdeyi olduğu gibi dönelim ki UI’da gösterebilesin
            var errorBody = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            var prefix = $"HTTP {(int)resp.StatusCode} {resp.StatusCode}";
            return (default, $"{prefix}: {errorBody}");
        }
    }

    // Backend payload: token/redirect/user (case farkından bağımsız)
    public record AuthResult(
        [property: JsonPropertyName("token")] string Token,
        [property: JsonPropertyName("redirect")] string Redirect,
        [property: JsonPropertyName("user")] UserDto User
    );
}
