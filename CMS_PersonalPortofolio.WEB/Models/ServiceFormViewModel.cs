using System.ComponentModel.DataAnnotations;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class ServiceFormViewModel
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Nama layanan/produk wajib diisi.")]
        [StringLength(150)]
        [Display(Name = "Nama layanan/produk")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deskripsi wajib diisi.")]
        [Display(Name = "Deskripsi")]
        public string Description { get; set; } = string.Empty;
    }
}
