using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class ArticleFormViewModel
    {
        public long ArticleID { get; set; }

        [Required(ErrorMessage = "Judul artikel wajib diisi")]
        [StringLength(200, ErrorMessage = "Judul maksimal 200 karakter")]
        [Display(Name = "Judul Artikel")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori wajib dipilih")]
        [Range(1, int.MaxValue, ErrorMessage = "Kategori wajib dipilih")]
        [Display(Name = "Kategori")]
        public long CategoryID { get; set; }

        [Required(ErrorMessage = "Konten artikel wajib diisi")]
        [Display(Name = "Konten")]
        public string Content { get; set; } = string.Empty;

        public List<SelectListItem> Categories { get; set; } = new();

    }
}

