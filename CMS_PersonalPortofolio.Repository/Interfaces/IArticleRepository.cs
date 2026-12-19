using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_PersonalPortofolio.DataAccess.Models;

namespace CMS_PersonalPortofolio.Repository.Interfaces
{
    public interface IArticleRepository
    {
        Task<List<Article>> GetAllAsync();
        Task<(List<Article> Items, int TotalCount)> GetPagedAsync(long? categoryId, string? search, int page, int pageSize);
        Task<List<Article>> GetLatestAsync(int count);
        Task<List<Article>> GetRelatedAsync(long categoryId, long excludeArticleId, int count);
        Task<Article?> GetByIdAsync(long id);
        Task<Article?> GetPublishedByIdAsync(long id);
        Task AddAsync(Article article);
        void Update(Article article);
        void Delete(Article article);
        Task<int> SaveAsync();

    }
}

