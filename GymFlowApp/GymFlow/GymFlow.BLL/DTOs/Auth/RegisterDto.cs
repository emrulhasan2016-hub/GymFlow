using System.ComponentModel.DataAnnotations;

namespace GymFlow.BLL.DTOs.Auth
{
    public class RegisterDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(72, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;
    }
}