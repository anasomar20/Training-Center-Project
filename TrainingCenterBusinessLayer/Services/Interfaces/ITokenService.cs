namespace TrainingCenterBusinessLayer.Services.Interfaces
{
    public class GeneratedTokens
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public string RefreshTokenHash { get; set; } = null!;
        public DateTime RefreshTokenExpiresAt { get; set; }
    }

    public interface ITokenService
    {
        /// <summary>
        /// Creates a signed JWT access token.
        /// userType distinguishes Student vs Instructor/Admin ids,
        /// since the two tables can share the same numeric id.
        /// </summary>
        string CreateAccessToken(int userId, string email, string role, string userType);

        /// <summary>
        /// Creates a new opaque refresh token plus its hash and expiry,
        /// ready to be persisted against the user record.
        /// </summary>
        GeneratedTokens CreateTokenPair(int userId, string email, string role, string userType);

        bool VerifyRefreshToken(string providedToken, string? storedHash);

        string HashRefreshToken(string token);
    }
}
