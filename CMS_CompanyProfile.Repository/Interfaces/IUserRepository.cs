using CMS_CompanyProfile.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_CompanyProfile.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(Users user);

        Task<Users?> GetByEmailAsync(string email);
        Task<Users?> GetByEmailAndPasswordAsync(string email, string password);
        Task<bool> IsExistsByEmail(string email);
        Task<int> SaveChangesAsync();

    }
}
