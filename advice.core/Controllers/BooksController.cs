using advice.core.DAL;
using advice.core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace advice.core.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBooksRepository _booksRepo;
        private readonly IFileService _fileService;
        private readonly ILogger<BooksController> _logger;
        private readonly IWebHostEnvironment _env;

        public BooksController(
            IBooksRepository booksRepo,
            IFileService fileService,
            ILogger<BooksController> logger,
            IWebHostEnvironment env)
        {
            _booksRepo = booksRepo;
            _fileService = fileService;
            _logger = logger;
            _env = env;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _booksRepo.GetAllAsync();
            return Ok(books);
        }

        [HttpGet("files/{folder}/{fileName}")]
        [AllowAnonymous]
        public IActionResult GetFile(string folder, string fileName)
        {
            var filePath = Path.Combine(_env.WebRootPath, folder, fileName);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = "application/pdf"; // or use a MIME mapping for other file types
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, contentType);
        }


        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> AddBook([FromForm] CreateBookDto dto)
        {
            _logger.LogInformation("Adding book with title: {Title}", dto.Title_en);
            var book = new DAL.Book
            {
                Title_en = dto.Title_en,
                Title_ar = dto.Title_ar,
                Category_en = dto.Category_en,
                Category_ar = dto.Category_ar
            };

            if (dto.ImageFile != null)
                book.Img = await _fileService.SaveAsync(dto.ImageFile, "images");

            if (dto.BookFile != null)
                book.FilePath = await _fileService.SaveAsync(dto.BookFile, "books");

            await _booksRepo.AddAsync(book);
            await _booksRepo.SaveChangesAsync();

            return Ok(book);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateBook(int id, [FromForm] CreateBookDto dto)
        {
            _logger.LogInformation("Updating book with id {Id} and title: {Title}", id, dto.Title_en);

            var book = await _booksRepo.GetByIdAsync(id);
            if (book == null) return NotFound();

            book.Title_en = dto.Title_en;
            book.Title_ar = dto.Title_ar;
            book.Category_en = dto.Category_en;
            book.Category_ar = dto.Category_ar;

            if (dto.ImageFile != null)
                book.Img = await _fileService.SaveAsync(dto.ImageFile, "images");

            if (dto.BookFile != null)
                book.FilePath = await _fileService.SaveAsync(dto.BookFile, "books");

            await _booksRepo.SaveChangesAsync();
            return Ok(book);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _booksRepo.GetByIdAsync(id);
            if (book == null) return NotFound();

            _booksRepo.Remove(book);
            await _booksRepo.SaveChangesAsync();

            return Ok();
        }
    }
}
