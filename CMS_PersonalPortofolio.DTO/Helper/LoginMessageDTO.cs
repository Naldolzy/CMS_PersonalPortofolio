using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_PersonalPortofolio.DTO.Account;

namespace CMS_PersonalPortofolio.DTO.Helper
{
    public class LoginMessageDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        
        public UserDTO? User { get; set; }
   
    }
}

