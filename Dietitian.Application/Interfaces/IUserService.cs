using System;
using Dietitian.Domain.DTO;

namespace Dietitian.Application.Interfaces
{
	public interface IUserService
	{
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByEmailAsync(string email);
        Task<bool> UpdateAsync(UserDto dto);
        Task<bool> UpdateAsync(DietitianRegisterDto dto);
        Task<bool> DeleteAsync(string email);
        Task<bool> UpdateAsync(UserRegisterDto dto);

    }
}

