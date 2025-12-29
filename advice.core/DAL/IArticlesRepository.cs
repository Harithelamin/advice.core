namespace advice.core.DAL
{
    public interface IArticlesRepository
    {
        Task<List<Article>> GetAllAsync();
        Task<Article?> GetByIdAsync(int id);
        Task AddAsync(Article article);
        void Remove(Article article);
        Task SaveChangesAsync();
    }
}
