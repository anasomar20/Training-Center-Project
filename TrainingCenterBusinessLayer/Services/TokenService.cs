using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TrainingCenterBusinessLayer.Services.Interfaces;

namespace TrainingCenterBusinessLayer.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string CreateAccessToken(int userId, string email, string role, string userType)
        {
            var jwtKey = _configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(jwtKey))
            {
                throw new InvalidOperationException(
                    "Jwt:Key is not configured. Set it via " +
                    "'dotnet user-secrets set \"Jwt:Key\" \"<a-long-random-value>\"' " +
                    "in the TrainingCenterAPI project.");
            }

            var issuer = _configuration["Jwt:Issuer"] ?? "TrainingCenterAPI";
            var audience = _configuration["Jwt:Audience"] ?? "TrainingCenterAPIUsers";
            var accessMinutes = _configuration.GetValue<int?>("Jwt:AccessTokenMinutes") ?? 30;

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role),
                new Claim("user_type", userType)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(accessMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public GeneratedTokens CreateTokenPair(int userId, string email, string role, string userType)
        {
            var refreshDays = _configuration.GetValue<int?>("Jwt:RefreshTokenDays") ?? 7;

            var accessToken = CreateAccessToken(userId, email, role, userType);
            var refreshToken = GenerateRefreshToken();

            return new GeneratedTokens
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                RefreshTokenHash = HashRefreshToken(refreshToken),
                RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(refreshDays)
            };
        }

        public bool VerifyRefreshToken(string providedToken, string? storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
                return false;

            return BCrypt.Net.BCrypt.Verify(providedToken, storedHash);
        }

        public string HashRefreshToken(string token)
        {
            return BCrypt.Net.BCrypt.HashPassword(token);
        }

        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
