using CMS_PersonalPortofolio.DataAccess.Models;
using CMS_PersonalPortofolio.DTO.Article;
using CMS_PersonalPortofolio.DTO.Helper;
using CMS_PersonalPortofolio.Repository.Interfaces;
using CMS_PersonalPortofolio.Service.Interfaces;

namespace CMS_PersonalPortofolio.Service.Implementations
{
    public class ArticleService : IArticleService
    {
        private readonly IArticleRepository _articleRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ArticleService(IArticleRepository articleRepository, ICategoryRepository categoryRepository)
        {
            _articleRepository = articleRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<List<ArticleDTO>> GetAllAsync()
        {
            var articles = await _articleRepository.GetAllAsync();
            return articles.Select(MapToDto).ToList();
        }

        public async Task<ArticlePagedResultDTO> GetPagedAsync(long? categoryId, string? search, int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 6;

            var (items, totalCount) = await _articleRepository.GetPagedAsync(categoryId, search, page, pageSize);

            return new ArticlePagedResultDTO
            {
                Items = items.Select(MapToDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<List<ArticleDTO>> GetLatestAsync(int count)
        {
            var articles = await _articleRepository.GetLatestAsync(count);
            return articles.Select(MapToDto).ToList();
        }

        public async Task<List<ArticleDTO>> GetRelatedAsync(long categoryId, long excludeArticleId, int count)
        {
            var articles = await _articleRepository.GetRelatedAsync(categoryId, excludeArticleId, count);
            return articles.Select(MapToDto).ToList();
        }

        public async Task<ArticleDTO?> GetByIdAsync(long id)
        {
            var article = await _articleRepository.GetByIdAsync(id);
            if (article == null) return null;

            return MapToDto(article);
        }

        public async Task<ArticleDTO?> GetPublishedByIdAsync(long id)
        {
            var article = await _articleRepository.GetPublishedByIdAsync(id);
            if (article == null) return null;

            return MapToDto(article);
        }

        public async Task<ActionMessageDTO> CreateAsync(string title, string content, long categoryId, long userId)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(content))
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Judul dan konten artikel wajib diisi." };
            }

            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null)
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Kategori yang dipilih tidak valid." };
            }

            var article = new Article
            {
                title = title.Trim(),
                slug = CreateSlug(title),
                excerpt = content.Trim().Length > 300 ? content.Trim()[..300] : content.Trim(),
                content = content.Trim(),
                category_id = categoryId,
                user_id = userId,
                status = "published",
                published_at = DateTime.Now,
                created_at = DateTime.Now
            };

            await _articleRepository.AddAsync(article);
            await _articleRepository.SaveAsync();

            return new ActionMessageDTO { IsSuccess = true, Message = "Artikel berhasil ditambahkan." };
        }

        public async Task<ActionMessageDTO> UpdateAsync(long id, string title, string content, long categoryId)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(content))
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Judul dan konten artikel wajib diisi." };
            }

            var article = await _articleRepository.GetByIdAsync(id);
            if (article == null)
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Artikel tidak ditemukan." };
            }

            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null)
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Kategori yang dipilih tidak valid." };
            }

            article.title = title.Trim();
            article.content = content.Trim();
            article.excerpt = article.content.Length > 300 ? article.content[..300] : article.content;
            article.category_id = categoryId;
            article.updated_at = DateTime.Now;

            _articleRepository.Update(article);
            await _articleRepository.SaveAsync();

            return new ActionMessageDTO { IsSuccess = true, Message = "Artikel berhasil diperbarui." };
        }

        public async Task<ActionMessageDTO> DeleteAsync(long id)
        {
            var article = await _articleRepository.GetByIdAsync(id);
            if (article == null)
            {
                return new ActionMessageDTO { IsSuccess = false, Message = "Artikel tidak ditemukan." };
            }

            _articleRepository.Delete(article);
            await _articleRepository.SaveAsync();

            return new ActionMessageDTO { IsSuccess = true, Message = "Artikel berhasil dihapus." };
        }

        private static string CreateSlug(string title)
        {
            var slug = System.Text.RegularExpressions.Regex.Replace(
                title.Trim().ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
            if (slug.Length > 180) slug = slug[..180].TrimEnd('-');
            return $"{(string.IsNullOrEmpty(slug) ? "artikel" : slug)}-{Guid.NewGuid():N}";
        }

        private static ArticleDTO MapToDto(Article article)
        {
            return new ArticleDTO
            {
                ArticleID = article.id,
                Title = article.title,
                Content = article.content,
                CategoryID = article.category_id ?? 0,
                CategoryName = article.Category?.name ?? "-",
                UserID = article.user_id,
                AuthorName = article.Users?.name ?? "-",
                CreatedAt = article.created_at ?? DateTime.Now
            };
        }
    }
}
