using CMS_PersonalPortofolio.Repository.Implementations;
using CMS_PersonalPortofolio.Repository.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CMS_PersonalPortofolio.Repository
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRepositories(
            this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IArticleRepository, ArticleRepository>();
            services.AddScoped<IContentRepository, ContentRepository>();

            return services;
        }
    }
}
