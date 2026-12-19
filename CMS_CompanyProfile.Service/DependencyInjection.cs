using CMS_CompanyProfile.Repository;
using CMS_CompanyProfile.Service.Implementations;
using CMS_CompanyProfile.Service.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CMS_CompanyProfile.Service
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServices(
            this IServiceCollection services)
        {
            // Repository registration
            services.AddRepositories();
            // Service registration
            services.AddScoped<IAuthService, AuthService>();
            //
            services.AddScoped<ICategoryService, CategoryService>();
            //
            services.AddScoped<IArticleService, ArticleService>();

            return services;
        }
    }
}