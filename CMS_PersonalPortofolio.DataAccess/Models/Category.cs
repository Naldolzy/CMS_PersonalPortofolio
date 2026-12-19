using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_PersonalPortofolio.DataAccess.Models
{
    [Table("categories")]
    public class Category
    {
        public long id { get; set; }

        [Required, MaxLength(100)]
        public string name { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string slug { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? description { get; set; }

        public DateTime? created_at { get; set; }

        public DateTime? updated_at { get; set; }

        public ICollection<Article>? Articles { get; set; }
            = new List<Article>();
    }
}

