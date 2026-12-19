using CMS_PersonalPortofolio.DTO.Article;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class ArticleDetailViewModel
    {
        public ArticleDTO Article { get; set; } = new();
        public List<ArticleDTO> RelatedArticles { get; set; } = new();
    }
}
