using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_PersonalPortofolio.DataAccess.Context;
using CMS_PersonalPortofolio.Repository.Interfaces;
using CMS_PersonalPortofolio.DataAccess.Models;

using Microsoft.EntityFrameworkCore;

namespace CMS_PersonalPortofolio.Repository.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDBContext _context;


        public UserRepository(AppDBContext context) { 
            _context = context;
        }
        public async Task AddAsync(Users user) { 
            await _context.Users.AddAsync(user);
        }
        public async Task<Users?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.email.ToLower() == email.ToLower());
        }

        public async Task<Users?> GetByEmailAndPasswordAsync(string email, string password)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.email.ToLower() == email.ToLower() && x.password == password);

        }


        public async Task<bool> IsExistsByEmail(string email)
        {
            return await _context.Users.AnyAsync(x => x.email.ToLower() == email.ToLower());

        }

        public Task<int> GetUserCountAsync() => _context.Users.CountAsync();

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();

        }
    }
}

