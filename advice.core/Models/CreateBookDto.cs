using Microsoft.AspNetCore.Http;

namespace advice.core.Models
{
    public class CreateBookDto
    {
        public string Title_en { get; set; } = null!;
        public string Title_ar { get; set; } = null!;
        public string Category_en { get; set; } = null!;
        public string Category_ar { get; set; } = null!;

        public IFormFile? ImageFile { get; set; }
        public IFormFile? BookFile { get; set; }
    }
}
