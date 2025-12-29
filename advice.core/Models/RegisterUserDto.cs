using System.ComponentModel.DataAnnotations;

namespace advice.core.Models
{
    public class RegisterUserDto
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }

        [Required]
        public string Password { get; set; } = default!;
    }
}
