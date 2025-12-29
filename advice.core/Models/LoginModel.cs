using System.ComponentModel.DataAnnotations;

namespace advice.core.Models
{
    public class LoginModel
    {
        [Required]
        public required string UserName { get; set; } = default!;

        [Required]
        public string password { get; set; } = default!;
    }
}
