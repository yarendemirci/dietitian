using System;
using Dietitian.Domain.Enum;

namespace Dietitian.Domain.DTO
{
	public class JwtDto
	{
        public Guid Id { get; set; }          
        public string Email { get; set; }      
        public UserRole Role { get; set; }     
    }
}

