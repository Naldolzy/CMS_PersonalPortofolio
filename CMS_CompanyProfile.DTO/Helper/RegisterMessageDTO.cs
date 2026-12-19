using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_CompanyProfile.DTO.Helper
{
    public class RegisterMessageDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
