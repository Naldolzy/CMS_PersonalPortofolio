using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_PersonalPortofolio.DataAccess.Models
{
    [Table("profiles")]
    public class CompanyInformation
    {
        public long Id { get; set; }

        [Required, MaxLength(100)]
        [Column("full_name")]
        public string FullName { get; set; } = "Personal Portofolio";

        [Required]
        [Column("about")]
        public string Profile { get; set; } = string.Empty;

        [Required]
        public string History { get; set; } = string.Empty;

        [Required]
        public string Vision { get; set; } = string.Empty;

        [Required]
        public string Mission { get; set; } = string.Empty;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
