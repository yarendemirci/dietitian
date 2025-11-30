using System;
namespace Dietitian.Application.Interfaces
{
	public interface IMailService
	{
        Task SendPasswordResetMail(string toMail, string resetLink);
    }
}

