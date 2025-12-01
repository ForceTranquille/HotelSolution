using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Hotel.Application.Services
{
    public class JwtService
    {
        private readonly string _key;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _expireMinutes;

        public JwtService(IConfiguration config)
        {
            _key = config["JwtSettings:Secret"]
                ?? throw new ArgumentNullException("JwtSettings:Secret is missing in appsettings.json");

            _issuer = config["JwtSettings:Issuer"]
                ?? throw new ArgumentNullException("JwtSettings:Issuer is missing in appsettings.json");

            _audience = config["JwtSettings:Audience"]
                ?? throw new ArgumentNullException("JwtSettings:Audience is missing in appsettings.json");

            var expireMinutesStr = config["JwtSettings:ExpireMinutes"]
                ?? throw new ArgumentNullException("JwtSettings:ExpireMinutes is missing in appsettings.json");

            if (!int.TryParse(expireMinutesStr, out _expireMinutes))
                throw new ArgumentException("JwtSettings:ExpireMinutes must be a valid integer");
        }



        public string GenerateToken(Guid userId, string email, string role)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _issuer,
                _audience,
                claims,
                expires: DateTime.UtcNow.AddMinutes(_expireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
