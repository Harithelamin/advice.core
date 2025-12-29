using advice.core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace advice.core.DAL
{
    public class ArticlesRepository : IArticlesRepository
    {
        private readonly SystemContekst _context;

        public ArticlesRepository(SystemContekst context)
        {
            _context = context;
        }

        public async Task<List<Article>> GetAllAsync()
        {
            return await _context.Articles.ToListAsync();
        }

        public async Task<Article?> GetByIdAsync(int id)
        {
            return await _context.Articles.FindAsync(id);
        }

        public async Task AddAsync(Article article)
        {
            await _context.Articles.AddAsync(article);
        }

        public void Remove(Article article)
        {
            _context.Articles.Remove(article);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
