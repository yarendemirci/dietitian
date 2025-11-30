using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Collections.Generic;
using Dietitian.Application.Interfaces;
using Dietitian.Application.Utilities;
using Dietitian.Domain.DTO;
using Dietitian.Domain.Enum;
using Dietitian.Domain.Interfaces;
using Dietitian.Domain;

namespace Dietitian.Application.Service
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtTokenGenerator _jwt;
        private readonly IMailService _mailService;

        public AuthService(IUnitOfWork unitOfWork, JwtTokenGenerator jwt, IMailService mailService)
        {
            _unitOfWork = unitOfWork;
            _jwt = jwt;
            _mailService = mailService;
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = (await _unitOfWork.Users.FindAsync(u => u.Email == dto.Email)).FirstOrDefault()
                       ?? throw new Exception("Kullanıcı bulunamadı");

            if (!PasswordHasher.VerifyPassword(dto.Password, user.PasswordHash))
                throw new Exception("Şifre yanlış");

            return _jwt.GenerateToken(new JwtDto { Id = user.UserId, Email = user.Email, Role = user.Role });
        }

        // === USER REGISTER ===
        public async Task<string> RegisterAsync(UserRegisterDto dto)
        {
            var exists = (await _unitOfWork.Users.FindAsync(u => u.Email == dto.Email)).Any();
            if (exists) throw new InvalidOperationException("Bu e-posta zaten kayıtlı");

            var user = new User
            {
               UserId= Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow,
                DateOfBirth = dto.DateOfBirth.Date,
                PhoneNumber = dto.PhoneNumber.Trim(),
                Gender = dto.Gender,
                HeightCm = dto.HeightCm,
                CurrentWeightKg = dto.CurrentWeightKg,
                TargetWeightKg = dto.TargetWeightKg


            };

            await _unitOfWork.Users.AddAsync(user);

            

            await _unitOfWork.SaveAsync();

            return _jwt.GenerateToken(new JwtDto { Id = user.UserId, Email = user.Email, Role = user.Role });
        }

        // === DIETITIAN REGISTER ===
        public async Task<string> RegisterAsync(DietitianRegisterDto dto)
        {
            var exists = (await _unitOfWork.Users.FindAsync(u => u.Email == dto.Email)).Any();
            if (exists) throw new InvalidOperationException("Bu e-posta zaten kayıtlı");

            var user = new User
            {
                UserId = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                Role = UserRole.Dietitian,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(user);

           

            await _unitOfWork.SaveAsync();

            return _jwt.GenerateToken(new JwtDto { Id = user.UserId, Email = user.Email, Role = user.Role });
        }

        public async Task<UserDto?> GetByEmailAsync(string email)

        {
            var e = email.Trim().ToLowerInvariant();
            var user = await _unitOfWork.Users.GetAsync(u => u.Email == email);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }

        public async Task<IEnumerable<UserDto>> GetGuidesAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return users.Select(u => new UserDto
            {
                Id = u.UserId,
                Email = u.Email,
                Role = u.Role.ToString(),
                FullName = u.FullName
            });
        }

        public async Task<bool> CheckUserByEmailAsync(string email)
        {
            var user = await _unitOfWork.Users.GetAsync(u => u.Email == email);
            return user != null;
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _unitOfWork.Users.GetAsync(u => u.Email == dto.Email)
                       ?? throw new Exception("Kullanıcı bulunamadı");

            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
            user.ResetToken = token;
            user.ResetTokenExpiration = DateTime.UtcNow.AddMinutes(15);
            await _unitOfWork.SaveAsync();

            await _mailService.SendPasswordResetMail(user.Email, token);
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _unitOfWork.Users.GetAsync(u =>
                u.ResetToken == dto.Token && u.ResetTokenExpiration > DateTime.UtcNow)
                ?? throw new Exception("Token geçersiz veya süresi dolmuş");

            user.PasswordHash = PasswordHasher.HashPassword(dto.NewPassword);
            user.ResetToken = null;
            user.ResetTokenExpiration = null;
            await _unitOfWork.SaveAsync();
        }
    }
}
