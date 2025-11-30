using System;
using Dietitian.Domain.Interfaces;
using Dietitian.Domain.DTO;
using Dietitian.Domain.Enum;

namespace Dietitian.Application.Interfaces
{
	public interface IAuthService
	{
        Task<string> LoginAsync(LoginDto dto);
        Task<string> RegisterAsync(DietitianRegisterDto dto);
        Task<string> RegisterAsync(UserRegisterDto dto);

        Task<UserDto?> GetByEmailAsync(string email);
        Task<IEnumerable<UserDto>> GetGuidesAsync();
        Task<bool> CheckUserByEmailAsync(string email);
        Task ForgotPasswordAsync(ForgotPasswordDto dto);
        Task ResetPasswordAsync(ResetPasswordDto dto);
    }
}

