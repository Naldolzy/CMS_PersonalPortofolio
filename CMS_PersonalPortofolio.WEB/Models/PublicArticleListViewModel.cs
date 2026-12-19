using CMS_PersonalPortofolio.DTO.Article;
using CMS_PersonalPortofolio.DTO.Category;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class PublicArticleListViewModel
    {
        public List<ArticleDTO> Articles { get; set; } = new();
        public List<CategoryDTO> Categories { get; set; } = new();
        public long? SelectedCategoryId { get; set; }
        public string? Search { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
    }
}
