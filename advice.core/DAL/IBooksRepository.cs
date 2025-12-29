using advice.core.Models;

namespace advice.core.DAL
{
    public interface IBooksRepository
    {
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task AddAsync(Book book);
        void Remove(Book book);
        Task SaveChangesAsync();
    }
}
