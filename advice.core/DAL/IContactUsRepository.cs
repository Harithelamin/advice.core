using advice.core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace advice.core.DAL
{
    public interface IContactUsRepository
    {
        Task<List<ContactUsMessage>> GetAllAsync();
        Task<ContactUsMessage?> GetByIdAsync(int id);
        Task AddAsync(ContactUsMessage message);
        void Remove(ContactUsMessage message);
        Task SaveChangesAsync();
    }
}
