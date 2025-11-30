using System;
using Dietitian.Domain.Enum;

namespace Dietitian.Domain.DTO
{
	public class UserRegisterDto	{
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserRole? Role { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public Gender Gender { get; set; }
        public int? HeightCm { get; set; }
        public decimal? TargetWeightKg { get; set; }
        public decimal? CurrentWeightKg { get; set; }
    }
}

