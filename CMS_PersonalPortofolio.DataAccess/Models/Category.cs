using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_PersonalPortofolio.DataAccess.Models
{
    public class Category
    {
        public long id { get; set; }

        [Required]
        public string name { get; set; } = string.Empty;

        public DateTime? created_at { get; set; }

        public DateTime? updated_at { get; set; }

        public ICollection<Article>? Articles { get; set; }
            = new List<Article>();
    }
}

