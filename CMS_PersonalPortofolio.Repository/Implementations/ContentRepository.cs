using CMS_PersonalPortofolio.DataAccess.Context;
using CMS_PersonalPortofolio.DataAccess.Models;
using CMS_PersonalPortofolio.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CMS_PersonalPortofolio.Repository.Implementations
{
    public class ContentRepository : IContentRepository
    {
        private readonly AppDBContext _context;

        public ContentRepository(AppDBContext context)
        {
            _context = context;
        }

        public Task<List<ServiceItem>> GetServicesAsync(bool publishedOnly = false)
        {
            var query = _context.ServiceItems.AsQueryable();
            if (publishedOnly)
                query = query.Where(x => x.Status == "published");

            return query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        }

        public Task<ServiceItem?> GetServiceAsync(long id) =>
            _context.ServiceItems.FirstOrDefaultAsync(x => x.Id == id);

        public async Task AddServiceAsync(ServiceItem service) =>
            await _context.ServiceItems.AddAsync(service);

        public void UpdateService(ServiceItem service) => _context.ServiceItems.Update(service);

        public void DeleteService(ServiceItem service) => _context.ServiceItems.Remove(service);

        public Task<List<CompanyInformation>> GetCompanyInformationAsync() =>
            _context.CompanyInformations.OrderByDescending(x => x.CreatedAt).ToListAsync();

        public Task<CompanyInformation?> GetCompanyInformationAsync(long id) =>
            _context.CompanyInformations.FirstOrDefaultAsync(x => x.Id == id);

        public async Task AddCompanyInformationAsync(CompanyInformation information) =>
            await _context.CompanyInformations.AddAsync(information);

        public void UpdateCompanyInformation(CompanyInformation information) =>
            _context.CompanyInformations.Update(information);

        public void DeleteCompanyInformation(CompanyInformation information) =>
            _context.CompanyInformations.Remove(information);

        public Task<int> SaveAsync() => _context.SaveChangesAsync();
    }
}
