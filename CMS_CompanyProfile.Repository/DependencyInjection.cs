using CMS_CompanyProfile.Repository.Implementations;
using CMS_CompanyProfile.Repository.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CMS_CompanyProfile.Repository
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRepositories(
            this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IArticleRepository, ArticleRepository>();

            return services;
        }
    }
}