using System;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Dietitian.Application.Interfaces;
using Dietitian.Application.Utilities;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Dietitian.Application.Service
{
    public class MailService : IMailService
    {
        private readonly EmailSettings _settings;
        private readonly IConfiguration _config;
        private readonly ILogger<MailService>? _logger;

        public MailService(
            IOptions<EmailSettings> options,
            IConfiguration config,
            ILogger<MailService>? logger = null)
        {
            _settings = options?.Value ?? throw new ArgumentNullException(nameof(options));
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _logger = logger;

            if (string.IsNullOrWhiteSpace(_settings.SmtpServer))
                throw new InvalidOperationException("EmailSettings:SmtpServer ayarı yok");

            if (_settings.SmtpPort == 0)
                _settings.SmtpPort = 587; // varsayılan
        }

        /// <summary>
        /// Şifre sıfırlama e-postası gönderir. 'token' parametresi konfigürasyona göre linkte kullanılır.
        /// </summary>
        public async Task SendPasswordResetMail(string toMail, string token)
        {
            if (string.IsNullOrWhiteSpace(toMail))
                throw new ArgumentException("toMail boş olamaz", nameof(toMail));
            if (string.IsNullOrWhiteSpace(_settings.SenderMail))
                throw new InvalidOperationException("EmailSettings:SenderMail ayarı boş");
            if (string.IsNullOrWhiteSpace(_settings.SenderPassword))
                throw new InvalidOperationException("EmailSettings:SenderPassword ayarı boş");
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("token boş olamaz", nameof(token));

            // Reset linkini konfigürasyondan oluştur
            var resetLink = BuildResetLinkFromConfig(token);
            var safeLink = HtmlEncoder.Default.Encode(resetLink);

            var msg = new MimeMessage();
            msg.From.Add(MailboxAddress.Parse(_settings.SenderMail));
            msg.To.Add(MailboxAddress.Parse(toMail.Trim()));
            msg.Subject = "Password Reset Request";

            // E-Posta gövdesi
            var builder = new BodyBuilder
            {
                HtmlBody =
                    "<p>You requested a password reset.</p>" +
                    "<p>Click the link below to set a new password:</p>" +
                    $"<p><a href=\"{safeLink}\">{safeLink}</a></p>" +
                    "<p>If you did not request this, you can safely ignore this email.</p>",
                TextBody =
                    "You requested a password reset.\n" +
                    "Open the link below to set a new password:\n" +
                    $"{resetLink}\n\n" +
                    "If you did not request this, you can ignore this email."
            };
            msg.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient { Timeout = 15000 };

            // Basit retry (maks 2 deneme)
            var attempt = 0;
            while (true)
            {
                try
                {
                    attempt++;
                    // Önce 587 + StartTLS
                    await smtp.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort, SecureSocketOptions.StartTls);
                    await smtp.AuthenticateAsync(_settings.SenderMail, _settings.SenderPassword);
                    await smtp.SendAsync(msg);
                    await smtp.DisconnectAsync(true);

                    _logger?.LogInformation("Password reset e-mail sent to {To}", toMail);
                    break;
                }
                catch (Exception ex) when (attempt == 1)
                {
                    // 587 başarısızsa Gmail için 465 deneyelim, diğerlerinde hatayı fırlat
                    var isGmail = string.Equals(_settings.SmtpServer, "smtp.gmail.com", StringComparison.OrdinalIgnoreCase);
                    _logger?.LogWarning(ex, "SMTP send attempt 1 failed. Gmail fallback={Fallback}", isGmail);

                    try { if (smtp.IsConnected) await smtp.DisconnectAsync(true); } catch { /* ignore */ }

                    if (!isGmail) throw new InvalidOperationException($"E-posta gönderilemedi: {ex.Message}", ex);

                    try
                    {
                        await smtp.ConnectAsync(_settings.SmtpServer, 465, SecureSocketOptions.SslOnConnect);
                        await smtp.AuthenticateAsync(_settings.SenderMail, _settings.SenderPassword);
                        await smtp.SendAsync(msg);
                        await smtp.DisconnectAsync(true);

                        _logger?.LogInformation("Password reset e-mail (fallback) sent to {To}", toMail);
                        break;
                    }
                    catch (Exception ex2)
                    {
                        _logger?.LogError(ex2, "SMTP Gmail fallback failed");
                        throw new InvalidOperationException($"E-posta gönderilemedi: {ex2.Message}", ex2);
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "SMTP send failed");
                    throw new InvalidOperationException($"E-posta gönderilemedi: {ex.Message}", ex);
                }
            }
        }
        /*private string BuildResetLinkFromConfig(string token)
       {
           var t = _config["App:ResetPasswordBaseUrl"];
           if (!string.IsNullOrWhiteSpace(t))
           {

               if (!t.Contains("{token}", StringComparison.OrdinalIgnoreCase))
               {
                   var sep = t.Contains('?') ? "&" : "?";
                   return $"{t}{sep}token={Uri.EscapeDataString(token)}";
               }
               return t.Replace("{token}", Uri.EscapeDataString(token));
           }

           var baseUrl = _config["App:BaseUrl"];
           var path = _config["App:ResetPasswordPath"];

           if (!string.IsNullOrWhiteSpace(baseUrl) && !string.IsNullOrWhiteSpace(path))
           {
               return $"{baseUrl.TrimEnd('/')}{path}?token={Uri.EscapeDataString(token)}";
           }


           return $"https://localhost:7285/Account/ResetPassword?token={Uri.EscapeDataString(token)}";
       }
        */

        private string BuildResetLinkFromConfig(string token)
        {
            var template = _config["App:ResetPasswordBaseUrl"];
            if (!string.IsNullOrWhiteSpace(template))
            {
                return template.Replace("{token}", Uri.EscapeDataString(token));
            }
            return $"https://localhost:7285/Account/ResetPassword?token={Uri.EscapeDataString(token)}";
        }

    }
}
