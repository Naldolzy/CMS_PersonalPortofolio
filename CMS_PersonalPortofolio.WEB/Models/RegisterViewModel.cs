using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Nama lengkap wajib di isi")]
        [Display(Name = "Nama Lengkap")]
        public string name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email wajib di isi")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password wajib di isi")]
        public string password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konfirmasi Password wajib di isi")]
        [Compare("password",ErrorMessage = "Password dan Konfirmasi Password tidak cocok")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}

