using CMS_PersonalPortofolio.Repository;
using CMS_PersonalPortofolio.Service.Implementations;
using CMS_PersonalPortofolio.Service.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CMS_PersonalPortofolio.Service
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
            services.AddScoped<IContentManagementService, ContentManagementService>();

            return services;
        }
    }
}
