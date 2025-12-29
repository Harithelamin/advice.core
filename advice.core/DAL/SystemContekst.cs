using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using advice.core.Models;

namespace advice.core.DAL
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title_en { get; set; }
        public string? Title_ar { get; set; } 
        public string? Category_en { get; set; } 
        public string? Category_ar { get; set; }

        public string? Img { get; set; }   
        public string? FilePath { get; set; } 
    }
    public class Article
    {
        public int Id { get; set; }

        public string? Title_en { get; set; }
        public string? Title_ar { get; set; }

        public string? FilePath { get; set; }
    }
    public class ContactUsMessage
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Mobile { get; set; } = null!;
        public string Message { get; set; } = null!;
        public List<string> FilePaths { get; set; } = new();

        public string? AdminReply { get; set; }
    }
    public class SystemContekst : IdentityDbContext<User>
    {
        public SystemContekst(DbContextOptions<SystemContekst> options)
            : base(options)
        {
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<ContactUsMessage> ContactUsMessages { get; set; }
    }
}
