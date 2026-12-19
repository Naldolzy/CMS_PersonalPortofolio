using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_PersonalPortofolio.WEB.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email wajib di isi")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password wajib di isi")]
        public string password { get; set; } = string.Empty;
    }
}

