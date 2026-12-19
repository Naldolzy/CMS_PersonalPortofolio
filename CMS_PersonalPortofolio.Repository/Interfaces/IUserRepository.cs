using CMS_PersonalPortofolio.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_PersonalPortofolio.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(Users user);

        Task<Users?> GetByEmailAsync(string email);
        Task<Users?> GetByEmailAndPasswordAsync(string email, string password);
        Task<bool> IsExistsByEmail(string email);
        Task<int> GetUserCountAsync();
        Task<int> SaveChangesAsync();

    }
}

