using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_PersonalPortofolio.DTO.Article
{
    public class ArticleDTO
    {
        public long ArticleID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public long CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public long UserID { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

    }
}

