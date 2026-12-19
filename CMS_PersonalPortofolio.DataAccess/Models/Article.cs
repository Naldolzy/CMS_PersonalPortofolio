using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_PersonalPortofolio.DataAccess.Models
{
    [Table("articles")]
    public class Article
    {
        public long id { get; set; }

        public long? category_id { get; set; }

        public long user_id { get; set; }

        public long? thumbnail_id { get; set; }

        [Required, MaxLength(200)]
        public string title { get; set; } = string.Empty;

        [Required, MaxLength(220)]
        public string slug { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? excerpt { get; set; }

        public string content { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string status { get; set; } = "draft";

        public DateTime? published_at { get; set; }

        [ForeignKey("category_id")]
        public Category? Category { get; set; }

        [ForeignKey("user_id")]
        public Users? Users { get; set; }

        public DateTime? created_at { get; set; }

        public DateTime? updated_at { get; set; }
    }
}

