using TrainingCenterBusinessLayer.DTOs.Auth;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Repositories.Interfaces;

namespace TrainingCenterBusinessLayer.Services
{
    public class AuthService : IAuthService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IInstructorRepository _instructorRepository;
        private readonly ITokenService _tokenService;

        public AuthService(
            IStudentRepository studentRepository,
            IInstructorRepository instructorRepository,
            ITokenService tokenService)
        {
            _studentRepository = studentRepository;
            _instructorRepository = instructorRepository;
            _tokenService = tokenService;
        }

        public async Task<AuthResult> LoginAsync(LoginRequest request)
        {
            var student = await _studentRepository.GetByEmailAsync(request.Email);
            if (student != null)
            {
                if (!BCrypt.Net.BCrypt.Verify(request.Password, student.PasswordHash))
                    return AuthResult.Fail(AuthResultStatus.InvalidCredentials);

                var tokens = _tokenService.CreateTokenPair(
                    student.StudentId, student.Email, "Student", "Student");

                student.RefreshTokenHash = tokens.RefreshTokenHash;
                student.RefreshTokenExpiresAt = tokens.RefreshTokenExpiresAt;
                student.RefreshTokenRevokedAt = null;
                await _studentRepository.UpdateStudentAsync(student);

                return AuthResult.Ok(new TokenResponse
                {
                    AccessToken = tokens.AccessToken,
                    RefreshToken = tokens.RefreshToken,
                    Role = "Student"
                });
            }

            var instructor = await _instructorRepository.GetByEmailAsync(request.Email);
            if (instructor != null)
            {
                if (!BCrypt.Net.BCrypt.Verify(request.Password, instructor.PasswordHash))
                    return AuthResult.Fail(AuthResultStatus.InvalidCredentials);

                var tokens = _tokenService.CreateTokenPair(
                    instructor.InstructorId, instructor.Email, instructor.Role, "Instructor");

                instructor.RefreshTokenHash = tokens.RefreshTokenHash;
                instructor.RefreshTokenExpiresAt = tokens.RefreshTokenExpiresAt;
                instructor.RefreshTokenRevokedAt = null;
                await _instructorRepository.UpdateInstructorAsync(instructor);

                return AuthResult.Ok(new TokenResponse
                {
                    AccessToken = tokens.AccessToken,
                    RefreshToken = tokens.RefreshToken,
                    Role = instructor.Role
                });
            }

            return AuthResult.Fail(AuthResultStatus.InvalidCredentials);
        }

        public async Task<AuthResult> RefreshAsync(RefreshRequest request)
        {
            var student = await _studentRepository.GetByEmailAsync(request.Email);
            if (student != null)
            {
                var check = ValidateRefreshToken(
                    request.RefreshToken, student.RefreshTokenHash,
                    student.RefreshTokenExpiresAt, student.RefreshTokenRevokedAt);

                if (check != null)
                    return AuthResult.Fail(check.Value);

                var tokens = _tokenService.CreateTokenPair(
                    student.StudentId, student.Email, "Student", "Student");

                student.RefreshTokenHash = tokens.RefreshTokenHash;
                student.RefreshTokenExpiresAt = tokens.RefreshTokenExpiresAt;
                student.RefreshTokenRevokedAt = null;
                await _studentRepository.UpdateStudentAsync(student);

                return AuthResult.Ok(new TokenResponse
                {
                    AccessToken = tokens.AccessToken,
                    RefreshToken = tokens.RefreshToken,
                    Role = "Student"
                });
            }

            var instructor = await _instructorRepository.GetByEmailAsync(request.Email);
            if (instructor != null)
            {
                var check = ValidateRefreshToken(
                    request.RefreshToken, instructor.RefreshTokenHash,
                    instructor.RefreshTokenExpiresAt, instructor.RefreshTokenRevokedAt);

                if (check != null)
                    return AuthResult.Fail(check.Value);

                var tokens = _tokenService.CreateTokenPair(
                    instructor.InstructorId, instructor.Email, instructor.Role, "Instructor");

                instructor.RefreshTokenHash = tokens.RefreshTokenHash;
                instructor.RefreshTokenExpiresAt = tokens.RefreshTokenExpiresAt;
                instructor.RefreshTokenRevokedAt = null;
                await _instructorRepository.UpdateInstructorAsync(instructor);

                return AuthResult.Ok(new TokenResponse
                {
                    AccessToken = tokens.AccessToken,
                    RefreshToken = tokens.RefreshToken,
                    Role = instructor.Role
                });
            }

            return AuthResult.Fail(AuthResultStatus.RefreshTokenInvalid);
        }

        public async Task LogoutAsync(LogoutRequest request)
        {
            var student = await _studentRepository.GetByEmailAsync(request.Email);
            if (student != null && _tokenService.VerifyRefreshToken(request.RefreshToken, student.RefreshTokenHash))
            {
                student.RefreshTokenRevokedAt = DateTime.UtcNow;
                await _studentRepository.UpdateStudentAsync(student);
                return;
            }

            var instructor = await _instructorRepository.GetByEmailAsync(request.Email);
            if (instructor != null && _tokenService.VerifyRefreshToken(request.RefreshToken, instructor.RefreshTokenHash))
            {
                instructor.RefreshTokenRevokedAt = DateTime.UtcNow;
                await _instructorRepository.UpdateInstructorAsync(instructor);
            }

        }

        private AuthResultStatus? ValidateRefreshToken(
            string providedToken, string? storedHash,
            DateTime? expiresAt, DateTime? revokedAt)
        {
            if (revokedAt != null)
                return AuthResultStatus.RefreshTokenRevoked;

            if (expiresAt == null || expiresAt <= DateTime.UtcNow)
                return AuthResultStatus.RefreshTokenExpired;

            if (!_tokenService.VerifyRefreshToken(providedToken, storedHash))
                return AuthResultStatus.RefreshTokenInvalid;

            return null;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string userType, ChangePasswordRequest request)
        {
            if (userType == "Student")
            {
                var student = await _studentRepository.GetByStudentIdAsync(userId);
                if (student == null || !BCrypt.Net.BCrypt.Verify(request.CurrentPassword, student.PasswordHash))
                    return false;

                student.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                student.RefreshTokenRevokedAt = DateTime.UtcNow;
                await _studentRepository.UpdateStudentAsync(student);
                return true;
            }

            if (userType == "Instructor")
            {
                var instructor = await _instructorRepository.GetByInstructorIdAsync(userId);
                if (instructor == null || !BCrypt.Net.BCrypt.Verify(request.CurrentPassword, instructor.PasswordHash))
                    return false;

                instructor.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                instructor.RefreshTokenRevokedAt = DateTime.UtcNow;
                await _instructorRepository.UpdateInstructorAsync(instructor);
                return true;
            }

            return false;
        }
    }
}
