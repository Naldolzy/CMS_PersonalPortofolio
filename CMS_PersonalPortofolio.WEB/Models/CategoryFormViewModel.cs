using System.ComponentModel.DataAnnotations;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class CategoryFormViewModel
    {
        public long CategoryID { get; set; }

        [Required(ErrorMessage = "Nama kategori wajib diisi")]
        [Display(Name = "Nama Kategori")]
        public string Name { get; set; } = string.Empty;

    }
}

