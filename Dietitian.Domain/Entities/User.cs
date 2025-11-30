using System;
using Dietitian.Domain.Entities;
using Dietitian.Domain.Enum;

namespace Dietitian.Domain
{
    public class User
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public UserRole Role { get; set; }

       
        public decimal? CurrentWeightKg { get; set; }
        public decimal? TargetWeightKg { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiration { get; set; }

        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }   
        public Gender Gender { get; set; }
        public int? HeightCm { get; set; }
        public ICollection<SatinAlim> SatinAlimlar { get; set; } = new List<SatinAlim>();
    }
}
