using CMS_CompanyProfile.DTO.Article;

namespace CMS_CompanyProfile.WEB.Models
{
    public class ArticleDetailViewModel
    {
        public ArticleDTO Article { get; set; } = new();
        public List<ArticleDTO> RelatedArticles { get; set; } = new();
    }
}