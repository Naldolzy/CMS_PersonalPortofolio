using CMS_PersonalPortofolio.DataAccess.Models;

namespace CMS_PersonalPortofolio.Repository.Interfaces
{
    public interface IContentRepository
    {
        Task<List<ServiceItem>> GetServicesAsync(bool publishedOnly = false);
        Task<ServiceItem?> GetServiceAsync(long id);
        Task AddServiceAsync(ServiceItem service);
        void UpdateService(ServiceItem service);
        void DeleteService(ServiceItem service);
        Task<List<CompanyInformation>> GetCompanyInformationAsync();
        Task<CompanyInformation?> GetCompanyInformationAsync(long id);
        Task AddCompanyInformationAsync(CompanyInformation information);
        void UpdateCompanyInformation(CompanyInformation information);
        void DeleteCompanyInformation(CompanyInformation information);
        Task<int> SaveAsync();
    }
}
