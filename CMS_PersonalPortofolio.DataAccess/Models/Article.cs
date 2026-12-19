using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_PersonalPortofolio.DataAccess.Models
{
    public class Article
    {
        public long id { get; set; }

        public long? category_id { get; set; }

        public long user_id { get; set; }

        public string title { get; set; } = string.Empty;

        public string content { get; set; } = string.Empty;

        [ForeignKey("category_id")]
        public Category? Category { get; set; }

        [ForeignKey("user_id")]
        public Users? Users { get; set; }

        public DateTime? created_at { get; set; }

        public DateTime? updated_at { get; set; }
    }
}

