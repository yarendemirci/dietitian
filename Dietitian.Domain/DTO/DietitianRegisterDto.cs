using System;
using Dietitian.Domain.Enum;

namespace Dietitian.Domain.DTO
{
	public class DietitianRegisterDto
	{
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserRole? Role { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public Gender Gender { get; set; }

    }
}

