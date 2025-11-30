// Dietitian.Application/Service/UserService.cs
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Dietitian.Application.Interfaces;
using Dietitian.Application.Utilities; // PasswordHasher
using Dietitian.Domain.DTO;
using Dietitian.Domain.Enum;
using Dietitian.Domain.Interfaces;

namespace Dietitian.Application.Service
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        private static string NormalizeEmail(string e) => e.Trim().ToLowerInvariant();

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return users.Select(u => new UserDto
            {
                Id = u.UserId,
                Email = u.Email,
                FullName = u.FullName,
                Role = u.Role.ToString()
            });
        }

        public async Task<UserDto?> GetByEmailAsync(string email)
        {
            var e = NormalizeEmail(email);
            var user = await _unitOfWork.Users.GetAsync(u => u.Email == e);
            if (user is null) return null;

            return new UserDto
            {
                Id = user.UserId,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role.ToString()
            };
        }

        // Basit güncelleme (Id + FullName + Role)
        public async Task<bool> UpdateAsync(UserDto dto)
        {
            var user = await _unitOfWork.Users.GetAsync(u => u.UserId == dto.Id);
            if (user is null) return false;

            user.FullName = dto.FullName;

            if (Enum.TryParse<UserRole>(dto.Role, true, out var parsed))
                user.Role = parsed;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();
            return true;
        }

        // *** EKSİK OLAN METOT: Diyetisyen’i e-posta ile güncelle ***
        public async Task<bool> UpdateAsync(DietitianRegisterDto dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.Email))
                return false;

            var e = NormalizeEmail(dto.Email);
            var user = await _unitOfWork.Users.GetAsync(u => u.Email == e);
            if (user is null) return false;
            if (user.Role != UserRole.Dietitian) return false;

            // Yalnızca gelen alanları güncelle
            if (!string.IsNullOrWhiteSpace(dto.FullName)) user.FullName = dto.FullName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) user.PhoneNumber = dto.PhoneNumber.Trim();
            if (dto.DateOfBirth != default) user.DateOfBirth = dto.DateOfBirth.Date;
            user.Gender = dto.Gender; 

            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.PasswordHash = PasswordHasher.HashPassword(dto.Password);

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(string email)
        {
            var e = NormalizeEmail(email);
            var user = await _unitOfWork.Users.GetAsync(u => u.Email == e);
            if (user is null) return false;

            _unitOfWork.Users.Delete(user);
            await _unitOfWork.SaveAsync();
            return true;

        }

        public async Task<bool> UpdateAsync(UserRegisterDto dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.Email))
                return false;

            var e = NormalizeEmail(dto.Email);
            var user = await _unitOfWork.Users.GetAsync(u => u.Email == e);
            if (user is null) return false;

            // Sadece "User" rolündekileri bu endpoint ile güncelle
            if (user.Role != UserRole.User) return false;

            // — Yalnızca gönderilen alanları güncelle —
            if (!string.IsNullOrWhiteSpace(dto.FullName))
                user.FullName = dto.FullName.Trim();

            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                user.PhoneNumber = dto.PhoneNumber.Trim();

            if (dto.DateOfBirth != default)
                user.DateOfBirth = dto.DateOfBirth.Date;

            // Enum (User entity'nizde Gender var)
            user.Gender = dto.Gender;

            if (dto.HeightCm.HasValue)
                user.HeightCm = dto.HeightCm;

            if (dto.CurrentWeightKg.HasValue)
                user.CurrentWeightKg = dto.CurrentWeightKg;

            if (dto.TargetWeightKg.HasValue)
                user.TargetWeightKg = dto.TargetWeightKg;

            // Şifre değişikliği opsiyonel
            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.PasswordHash = PasswordHasher.HashPassword(dto.Password);

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();
            return true;
        }

    }
}
