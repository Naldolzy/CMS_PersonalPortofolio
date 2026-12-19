using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_PersonalPortofolio.DataAccess.Context;
using CMS_PersonalPortofolio.DataAccess.Models;
using CMS_PersonalPortofolio.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CMS_PersonalPortofolio.Repository.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDBContext _context;

        public CategoryRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);

        }

        public void Delete(Category category)
        {
            _context.Categories.Remove(category);
        }

        public async Task<List<Category>> GetAllAsync()
        {
            var  result = await _context.Categories.Include(c => c.Articles)
                          .OrderByDescending(c => c.created_at)
                          .ToListAsync();
            return result;
        }

        public async Task<Category?> GetByIdAsync(long id)
        {
            var result = await _context.Categories
                        .Include(x => x.Articles)
                        .FirstOrDefaultAsync(x => x.id == id);
            return result;
        }

        public async Task<bool> HasArticlesAsync(long categoryId)
        {
            return await _context.Articles.AnyAsync(x => x.category_id == categoryId);
        }

        public async Task<bool> IsNameExistsAsync(string name, long? excludeId = null)
        {
            return await _context.Categories
                .AnyAsync(x => x.name.Trim().ToLower() == name.Trim().ToLower() && (!excludeId.HasValue || x.id == excludeId.Value));
        }

        public Task<bool> IsSlugExistsAsync(string slug, long? excludeId = null) =>
            _context.Categories.AnyAsync(x => x.slug == slug && (!excludeId.HasValue || x.id != excludeId.Value));

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }
    }
}

