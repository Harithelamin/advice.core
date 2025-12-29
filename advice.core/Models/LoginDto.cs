using System.ComponentModel.DataAnnotations;

namespace advice.core.Models
{
    public class LoginDto
    {
        [Required]
        public string? UserName { get; set; } = default!;
        public string? Password { get; set; }
    }
}
