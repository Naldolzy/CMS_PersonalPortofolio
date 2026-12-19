using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_PersonalPortofolio.DataAccess.Models;
using CMS_PersonalPortofolio.DTO.Category;
using CMS_PersonalPortofolio.DTO.Helper;
using CMS_PersonalPortofolio.Repository.Interfaces;
using CMS_PersonalPortofolio.Service.Interfaces;

namespace CMS_PersonalPortofolio.Service.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<ActionMessageDTO> CreateAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Nama kategori tidak boleh kosong." };
            }

            if (await _categoryRepository.IsNameExistsAsync(name))
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Nama kategori sudah ada." };
            }

            var category = new Category
            {
                name = name.Trim(),
                created_at = DateTime.Now
            };

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveAsync();

            return new ActionMessageDTO { IsSuccess = true, Message = "Kategori berhasil ditambahkan." };
        }

        public async Task<ActionMessageDTO> DeleteAsync(long id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Kategori tidak ditemukan." };
            }

            if (await _categoryRepository.HasArticlesAsync(id))
            {
                return new ActionMessageDTO
                {
                    IsSuccess = false,
                    Message = "Kategori tidak dapat dihapus karena masih digunakan oleh artikel."
                };
            }

            _categoryRepository.Delete(category);
            await _categoryRepository.SaveAsync();

            return new ActionMessageDTO { IsSuccess = true, Message = "Kategori berhasil dihapus." };
        }

        public async Task<List<CategoryDTO>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Select(x => new CategoryDTO
            {
                CategoryID = x.id,
                Name = x.name,
                CreatedAt = x.created_at ?? DateTime.Now,
                ArticleCount = x.Articles?.Count ?? 0
            }).ToList();
        }

        public async Task<CategoryDTO?> GetByIdAsync(long id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return null;

            return new CategoryDTO
            {
                CategoryID = category.id,
                Name = category.name,
                CreatedAt = category.created_at ?? DateTime.Now,
                ArticleCount = category.Articles?.Count ?? 0
            };
        }

        public async Task<ActionMessageDTO> UpdateAsync(long id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Nama kategori tidak boleh kosong." };
            }

            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Kategori tidak ditemukan." };
            }

            if (await _categoryRepository.IsNameExistsAsync(name, id))
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Nama kategori sudah digunakan." };
            }

            category.name = name.Trim();
            _categoryRepository.Update(category);
            await _categoryRepository.SaveAsync();

            return new ActionMessageDTO { IsSuccess = true, Message = "Kategori berhasil diperbarui." };
        }
    }
}
