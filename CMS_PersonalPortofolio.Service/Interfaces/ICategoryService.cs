using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_PersonalPortofolio.DTO.Category;
using CMS_PersonalPortofolio.DTO.Helper;

namespace CMS_PersonalPortofolio.Service.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllAsync();
        Task<CategoryDTO?> GetByIdAsync(long id);
        Task<ActionMessageDTO> CreateAsync(string name);
        Task<ActionMessageDTO> UpdateAsync(long id,string name);
        Task<ActionMessageDTO> DeleteAsync(long id);
    }
}

