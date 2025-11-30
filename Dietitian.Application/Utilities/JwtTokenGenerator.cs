using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Dietitian.Domain.DTO;

// Alias: doğru Claim sınıfı
using JwtClaim = System.Security.Claims.Claim;
using JwtClaimTypes = System.Security.Claims.ClaimTypes;

namespace Dietitian.Application.Utilities
{
    public class JwtTokenGenerator
    {
        private readonly IConfiguration _config;

        public JwtTokenGenerator(IConfiguration config) => _config = config;

        public string GenerateToken(JwtDto jwtDto)
        {
            // Config kontrolü (hataları erken yakala)
            var keyStr = _config["Jwt:Key"]
                         ?? throw new InvalidOperationException("Jwt:Key missing");
            var issuer = _config["Jwt:Issuer"]
                         ?? throw new InvalidOperationException("Jwt:Issuer missing");
            var audience = _config["Jwt:Audience"]
                           ?? throw new InvalidOperationException("Jwt:Audience missing");

            var now = DateTime.UtcNow;

            var claims = new List<JwtClaim>
            {
                new JwtClaim(JwtClaimTypes.NameIdentifier, jwtDto.Id.ToString()),
                new JwtClaim(JwtClaimTypes.Email, jwtDto.Email),
                new JwtClaim(JwtClaimTypes.Role, jwtDto.Role.ToString()),

                // Opsiyonel: standart registered claim’ler
                new JwtClaim(JwtRegisteredClaimNames.Sub, jwtDto.Id.ToString()),
                new JwtClaim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new JwtClaim(JwtRegisteredClaimNames.Iat,
                             new DateTimeOffset(now).ToUnixTimeSeconds().ToString(),
                             System.Security.Claims.ClaimValueTypes.Integer64)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: now,                 // nbf
                expires: now.AddHours(2),       // exp
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
