using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_CompanyProfile.DTO.Account;
using CMS_CompanyProfile.DTO.Helper;

namespace CMS_CompanyProfile.Service.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string Message, UserDTO? User)> LoginAsync(LoginDTO loginDto);
        Task<(bool Success, string Message)> RegisterAsync(RegisterDTO registerDto);

    }
}
