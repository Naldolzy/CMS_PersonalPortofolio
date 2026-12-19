using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_PersonalPortofolio.DataAccess.Models
{
    [Table("projects")]
    public class ServiceItem
    {
        [Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(200)]
        [Column("title")]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(220)]
        public string Slug { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string Status { get; set; } = "published";

        [Column("is_featured")]
        public bool IsFeatured { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
