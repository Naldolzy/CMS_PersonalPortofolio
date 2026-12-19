using CMS_PersonalPortofolio.DTO.Article;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class DashboardViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public int TotalArticles { get; set; }
        public int TotalCategories { get; set; }
        public List<ArticleDTO> RecentArticles { get; set; } = new();

    }
}

