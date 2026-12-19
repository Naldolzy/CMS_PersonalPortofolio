using CMS_CompanyProfile.DTO.Article;
using CMS_CompanyProfile.DTO.Category;

namespace CMS_CompanyProfile.WEB.Models
{
    public class HomeViewModel
    {
        public List<ArticleDTO> LatestArticles { get; set; } = new();
        public List<CategoryDTO> Categories { get; set; } = new();
    }
}