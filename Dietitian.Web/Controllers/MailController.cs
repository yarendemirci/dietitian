using Dietitian.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[Authorize]
[Route("mail")]
public class MailController : Controller
{
    private readonly IMailService _mail;
    public MailController(IMailService mail) => _mail = mail;

    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index() => View();

    [HttpPost("send")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string to, string link)
    {
        if (string.IsNullOrWhiteSpace(to))
        {
            TempData["msg"] = "Alıcı adresi boş olamaz.";
            return RedirectToAction(nameof(Index));
        }

        // Eğer link boşsa otomatik oluştur
        if (string.IsNullOrWhiteSpace(link))
        {
            link = $"{Request.Scheme}://{Request.Host}/reset?token={Guid.NewGuid():N}";
        }

        await _mail.SendPasswordResetMail(to, link);
        TempData["msg"] = "Mail başarıyla gönderildi!";
        return RedirectToAction(nameof(Index));
    }
}
