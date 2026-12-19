using System.ComponentModel.DataAnnotations;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class CompanyInformationFormViewModel
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Profil perusahaan wajib diisi.")]
        [Display(Name = "Profil perusahaan")]
        public string Profile { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sejarah perusahaan wajib diisi.")]
        [Display(Name = "Sejarah perusahaan")]
        public string History { get; set; } = string.Empty;

        [Required(ErrorMessage = "Visi perusahaan wajib diisi.")]
        [Display(Name = "Visi")]
        public string Vision { get; set; } = string.Empty;

        [Required(ErrorMessage = "Misi perusahaan wajib diisi.")]
        [Display(Name = "Misi")]
        public string Mission { get; set; } = string.Empty;
    }
}
