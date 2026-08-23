using TrainingCenterBusinessLayer.DTOs.Auth;

namespace TrainingCenterBusinessLayer.Services.Interfaces
{
    public enum AuthResultStatus
    {
        Success,
        InvalidCredentials,
        RefreshTokenInvalid,
        RefreshTokenExpired,
        RefreshTokenRevoked
    }

    public class AuthResult
    {
        public AuthResultStatus Status { get; set; }
        public TokenResponse? Tokens { get; set; }

        public static AuthResult Fail(AuthResultStatus status) => new() { Status = status };
        public static AuthResult Ok(TokenResponse tokens) => new() { Status = AuthResultStatus.Success, Tokens = tokens };
    }

    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(LoginRequest request);
        Task<AuthResult> RefreshAsync(RefreshRequest request);
        Task LogoutAsync(LogoutRequest request);

        Task<bool> ChangePasswordAsync(int userId, string userType, ChangePasswordRequest request);
    }
}
