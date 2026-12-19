using CMS_PersonalPortofolio.DataAccess.Models;
using CMS_PersonalPortofolio.Repository.Interfaces;
using CMS_PersonalPortofolio.Service.Interfaces;

namespace CMS_PersonalPortofolio.Service.Implementations
{
    public class ContentManagementService : IContentManagementService
    {
        private readonly IContentRepository _contentRepository;

        public ContentManagementService(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public Task<List<ServiceItem>> GetServicesAsync(bool publishedOnly = false) =>
            _contentRepository.GetServicesAsync(publishedOnly);

        public Task<ServiceItem?> GetServiceAsync(long id) => _contentRepository.GetServiceAsync(id);

        public async Task CreateServiceAsync(string name, string description)
        {
            await _contentRepository.AddServiceAsync(new ServiceItem
            {
                Name = name.Trim(),
                Slug = CreateSlug(name),
                Description = description.Trim(),
                Status = "published",
                CreatedAt = DateTime.Now
            });
            await _contentRepository.SaveAsync();
        }

        public async Task<bool> UpdateServiceAsync(long id, string name, string description)
        {
            var service = await _contentRepository.GetServiceAsync(id);
            if (service == null) return false;

            service.Name = name.Trim();
            service.Slug = CreateSlug(name);
            service.Description = description.Trim();
            service.Status = "published";
            service.UpdatedAt = DateTime.Now;
            _contentRepository.UpdateService(service);
            await _contentRepository.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteServiceAsync(long id)
        {
            var service = await _contentRepository.GetServiceAsync(id);
            if (service == null) return false;

            _contentRepository.DeleteService(service);
            await _contentRepository.SaveAsync();
            return true;
        }

        public Task<List<CompanyInformation>> GetCompanyInformationAsync() =>
            _contentRepository.GetCompanyInformationAsync();

        public Task<CompanyInformation?> GetCompanyInformationAsync(long id) =>
            _contentRepository.GetCompanyInformationAsync(id);

        public async Task CreateCompanyInformationAsync(string profile, string history, string vision, string mission)
        {
            await _contentRepository.AddCompanyInformationAsync(new CompanyInformation
            {
                FullName = "Personal Portofolio",
                Profile = profile.Trim(),
                History = history.Trim(),
                Vision = vision.Trim(),
                Mission = mission.Trim(),
                CreatedAt = DateTime.Now
            });
            await _contentRepository.SaveAsync();
        }

        public async Task<bool> UpdateCompanyInformationAsync(long id, string profile, string history, string vision, string mission)
        {
            var information = await _contentRepository.GetCompanyInformationAsync(id);
            if (information == null) return false;

            information.Profile = profile.Trim();
            information.History = history.Trim();
            information.Vision = vision.Trim();
            information.Mission = mission.Trim();
            information.UpdatedAt = DateTime.Now;
            _contentRepository.UpdateCompanyInformation(information);
            await _contentRepository.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteCompanyInformationAsync(long id)
        {
            var information = await _contentRepository.GetCompanyInformationAsync(id);
            if (information == null) return false;

            _contentRepository.DeleteCompanyInformation(information);
            await _contentRepository.SaveAsync();
            return true;
        }

        private static string CreateSlug(string value)
        {
            var slug = System.Text.RegularExpressions.Regex.Replace(
                value.Trim().ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
            if (slug.Length > 180) slug = slug[..180].TrimEnd('-');
            return $"{(string.IsNullOrEmpty(slug) ? "layanan" : slug)}-{Guid.NewGuid():N}";
        }
    }
}
