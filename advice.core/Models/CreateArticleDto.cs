namespace advice.core.Models
{
    public class CreateArticleDto
    {
        public string Title_en { get; set; } = null!;
        public string Title_ar { get; set; } = null!;

        public IFormFile? ArticleFile { get; set; }
    }
}
