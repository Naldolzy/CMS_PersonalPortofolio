using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_PersonalPortofolio.DTO.Helper
{
    public class ActionMessageDTO
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}

