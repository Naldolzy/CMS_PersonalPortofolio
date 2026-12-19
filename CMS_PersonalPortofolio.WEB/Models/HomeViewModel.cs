using CMS_PersonalPortofolio.DTO.Article;
using CMS_PersonalPortofolio.DTO.Category;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class HomeViewModel
    {
        public List<ArticleDTO> LatestArticles { get; set; } = new();
        public List<CategoryDTO> Categories { get; set; } = new();
    }
}
