using advice.core.DAL;
using advice.core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace advice.core.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticlesController : ControllerBase
    {
        private readonly IArticlesRepository _articlesRepo;
        private readonly IFileService _fileService;
        private readonly ILogger<ArticlesController> _logger;

        public ArticlesController(
            IArticlesRepository articlesRepo,
            IFileService fileService,
            ILogger<ArticlesController> logger)
        {
            _articlesRepo = articlesRepo;
            _fileService = fileService;
            _logger = logger;
        }

        // GET api/articles
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetArticles()
        {
            var articles = await _articlesRepo.GetAllAsync();
            return Ok(articles);
        }

        // POST api/articles
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> AddArticle([FromForm] CreateArticleDto dto)
        {
            var article = new Article
            {
                Title_en = dto.Title_en,
                Title_ar = dto.Title_ar
            };

            if (dto.ArticleFile != null)
            {
                article.FilePath = await _fileService.SaveAsync(dto.ArticleFile, "articles");
            }

            await _articlesRepo.AddAsync(article);
            await _articlesRepo.SaveChangesAsync();

            return Ok(article);
        }

        // PUT api/articles/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateArticle(int id, [FromForm] CreateArticleDto dto)
        {
            var article = await _articlesRepo.GetByIdAsync(id);
            if (article == null) return NotFound();

            article.Title_en = dto.Title_en;
            article.Title_ar = dto.Title_ar;

            if (dto.ArticleFile != null)
            {
                article.FilePath = await _fileService.SaveAsync(dto.ArticleFile, "articles");
            }

            await _articlesRepo.SaveChangesAsync();
            return Ok(article);
        }

        // DELETE api/articles/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            var article = await _articlesRepo.GetByIdAsync(id);
            if (article == null) return NotFound();

            _articlesRepo.Remove(article);
            await _articlesRepo.SaveChangesAsync();

            return Ok();
        }
    }
}
