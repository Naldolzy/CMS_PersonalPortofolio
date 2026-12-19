using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_PersonalPortofolio.DataAccess.Models;

namespace CMS_PersonalPortofolio.Repository.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(long id);
        Task<bool> IsNameExistsAsync(string name, long? excludeId = null);
        Task<bool> IsSlugExistsAsync(string slug, long? excludeId = null);
        Task<bool> HasArticlesAsync(long categoryId);
        Task AddAsync(Category category);
        void Update(Category category);
        void Delete(Category category);
        Task<int> SaveAsync();

    }
}

