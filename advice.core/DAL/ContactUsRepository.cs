using advice.core.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace advice.core.DAL
{
    public class ContactUsRepository : IContactUsRepository
    {
        private readonly SystemContekst _context;

        public ContactUsRepository(SystemContekst context)
        {
            _context = context;
        }

        public async Task<List<ContactUsMessage>> GetAllAsync()
        {
            return await _context.ContactUsMessages
                                 .AsNoTracking()
                                 .ToListAsync();
        }

        public async Task<ContactUsMessage?> GetByIdAsync(int id)
        {
            return await _context.ContactUsMessages.FindAsync(id);
        }

        public async Task AddAsync(ContactUsMessage message)
        {
            await _context.ContactUsMessages.AddAsync(message);
        }

        public void Remove(ContactUsMessage message)
        {
            _context.ContactUsMessages.Remove(message);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
