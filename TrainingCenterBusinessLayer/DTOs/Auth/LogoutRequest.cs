using System.ComponentModel.DataAnnotations;

namespace TrainingCenterBusinessLayer.DTOs.Auth
{
    public class LogoutRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string RefreshToken { get; set; } = null!;
    }
}
