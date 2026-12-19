using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_PersonalPortofolio.DTO.Category
{
    public class CategoryDTO
    {
        public long CategoryID { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int ArticleCount { get; set; }

    }
}

