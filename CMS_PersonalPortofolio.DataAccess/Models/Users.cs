using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_PersonalPortofolio.DataAccess.Models
{
    [Table("users")]
    public class Users
    {
        public long id { get; set; }

        [Required, MaxLength(100)]
        public string name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string email { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string password { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string role { get; set; } = "editor";

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        public DateTime? created_at { get; set; }

        public DateTime? updated_at { get; set; }

        public ICollection<Article>? articles { get; set; }
            = new List<Article>();
    }
}

