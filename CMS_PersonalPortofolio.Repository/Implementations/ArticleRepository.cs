using CMS_PersonalPortofolio.DataAccess.Context;
using CMS_PersonalPortofolio.DataAccess.Models;
using CMS_PersonalPortofolio.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CMS_PersonalPortofolio.Repository.Implementations
{
    public class ArticleRepository : IArticleRepository
    {
        private readonly AppDBContext _context;

        public ArticleRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<List<Article>> GetAllAsync()
        {
            return await _context.Articles
                .Include(x => x.Category)
                .Include(x => x.Users)
                .OrderByDescending(x => x.created_at)
                .ToListAsync();
        }

        public async Task<(List<Article> Items, int TotalCount)> GetPagedAsync(long? categoryId, string? search, int page, int pageSize)
        {
            var query = _context.Articles
                .Include(x => x.Category)
                .Include(x => x.Users)
                .Where(x => x.status == "published")
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(x => x.category_id == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(x =>
                    x.title.ToLower().Contains(keyword) ||
                    x.content.ToLower().Contains(keyword));
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.created_at)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<List<Article>> GetLatestAsync(int count)
        {
            return await _context.Articles
                .Include(x => x.Category)
                .Include(x => x.Users)
                .Where(x => x.status == "published")
                .OrderByDescending(x => x.created_at)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Article>> GetRelatedAsync(long categoryId, long excludeArticleId, int count)
        {
            return await _context.Articles
                .Include(x => x.Category)
                .Include(x => x.Users)
                .Where(x => x.status == "published" && x.category_id == categoryId && x.id != excludeArticleId)
                .OrderByDescending(x => x.created_at)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Article?> GetByIdAsync(long id)
        {
            return await _context.Articles
                .Include(x => x.Category)
                .Include(x => x.Users)
                .FirstOrDefaultAsync(x => x.id == id);
        }

        public Task<Article?> GetPublishedByIdAsync(long id) =>
            _context.Articles
                .Include(x => x.Category)
                .Include(x => x.Users)
                .FirstOrDefaultAsync(x => x.id == id && x.status == "published");

        public async Task AddAsync(Article article)
        {
            await _context.Articles.AddAsync(article);
        }

        public void Update(Article article)
        {
            _context.Articles.Update(article);
        }

        public void Delete(Article article)
        {
            _context.Articles.Remove(article);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
