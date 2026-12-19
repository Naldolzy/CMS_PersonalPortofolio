using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_PersonalPortofolio.DTO.Account;
using CMS_PersonalPortofolio.DTO.Helper;

namespace CMS_PersonalPortofolio.Service.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string Message, UserDTO? User)> LoginAsync(LoginDTO loginDto);
        Task<(bool Success, string Message)> RegisterAsync(RegisterDTO registerDto);

    }
}

