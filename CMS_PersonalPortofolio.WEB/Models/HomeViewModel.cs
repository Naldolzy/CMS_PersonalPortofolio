using CMS_PersonalPortofolio.DTO.Article;
using CMS_PersonalPortofolio.DTO.Category;
using CMS_PersonalPortofolio.DataAccess.Models;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class HomeViewModel
    {
        public List<ArticleDTO> LatestArticles { get; set; } = new();
        public List<CategoryDTO> Categories { get; set; } = new();
        public List<ServiceItem> Services { get; set; } = new();
    }
}
