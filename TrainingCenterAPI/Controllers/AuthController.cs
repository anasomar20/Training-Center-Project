using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using TrainingCenterBusinessLayer.DTOs.Auth;
using TrainingCenterBusinessLayer.Services.Interfaces;

namespace TrainingCenterAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        [EnableRateLimiting("AuthLimiter")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var result = await _authService.LoginAsync(request);

            if (result.Status != AuthResultStatus.Success)
            {
                _logger.LogWarning(
                    "Failed login attempt. Email={Email}, IP={IP}",
                    request.Email, ip);

                return Unauthorized(new { message = "Invalid credentials" });
            }

            _logger.LogInformation(
                "Successful login. Email={Email}, Role={Role}, IP={IP}",
                request.Email, result.Tokens!.Role, ip);

            return Ok(result.Tokens);
        }

        [HttpPost("refresh")]
        [EnableRateLimiting("AuthLimiter")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var result = await _authService.RefreshAsync(request);

            if (result.Status != AuthResultStatus.Success)
            {
                _logger.LogWarning(
                    "Failed refresh attempt. Email={Email}, Reason={Reason}, IP={IP}",
                    request.Email, result.Status, ip);

                return Unauthorized(new { message = "Invalid refresh request" });
            }

            _logger.LogInformation(
                "Successful refresh. Email={Email}, IP={IP}",
                request.Email, ip);

            return Ok(result.Tokens);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
        {
            // Always returns 200 regardless of outcome, so the response
            // never reveals whether an account or refresh token exists.
            await _authService.LogoutAsync(request);
            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userType = User.FindFirstValue("user_type");

            if (userIdClaim == null || userType == null || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var success = await _authService.ChangePasswordAsync(userId, userType, request);

            if (!success)
                return BadRequest(new { message = "Current password is incorrect." });

            return Ok(new { message = "Password changed successfully. Please log in again." });
        }
    }
}
