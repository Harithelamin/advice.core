namespace advice.core.DAL
{
    public interface IFileService
    {
        Task<string> SaveAsync(IFormFile file, string folder);
    }
}
