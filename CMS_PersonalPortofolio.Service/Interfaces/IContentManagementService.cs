using CMS_PersonalPortofolio.DataAccess.Models;

namespace CMS_PersonalPortofolio.Service.Interfaces
{
    public interface IContentManagementService
    {
        Task<List<ServiceItem>> GetServicesAsync(bool publishedOnly = false);
        Task<ServiceItem?> GetServiceAsync(long id);
        Task CreateServiceAsync(string name, string description);
        Task<bool> UpdateServiceAsync(long id, string name, string description);
        Task<bool> DeleteServiceAsync(long id);
        Task<List<CompanyInformation>> GetCompanyInformationAsync();
        Task<CompanyInformation?> GetCompanyInformationAsync(long id);
        Task CreateCompanyInformationAsync(string profile, string history, string vision, string mission);
        Task<bool> UpdateCompanyInformationAsync(long id, string profile, string history, string vision, string mission);
        Task<bool> DeleteCompanyInformationAsync(long id);
    }
}
