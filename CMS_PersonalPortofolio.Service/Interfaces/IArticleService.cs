using CMS_PersonalPortofolio.DTO.Article;
using CMS_PersonalPortofolio.DTO.Helper;

namespace CMS_PersonalPortofolio.Service.Interfaces
{
    public interface IArticleService
    {
        Task<List<ArticleDTO>> GetAllAsync();
        Task<ArticlePagedResultDTO> GetPagedAsync(long? categoryId, string? search, int page, int pageSize);
        Task<List<ArticleDTO>> GetLatestAsync(int count);
        Task<List<ArticleDTO>> GetRelatedAsync(long categoryId, long excludeArticleId, int count);
        Task<ArticleDTO?> GetByIdAsync(long id);
        Task<ArticleDTO?> GetPublishedByIdAsync(long id);
        Task<ActionMessageDTO> CreateAsync(string title, string content, long categoryId, long userId);
        Task<ActionMessageDTO> UpdateAsync(long id, string title, string content, long categoryId);
        Task<ActionMessageDTO> DeleteAsync(long id);
    }
}
