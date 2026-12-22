using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pubs.Application.Titles;
using Pubs.Infrastructure.Options;
using Pubs.Infrastructure.Titles;

namespace Pubs.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<DatabaseOptions> (configuration.GetSection(DatabaseOptions.SectionName));
            services.AddScoped<ITitleRepository, DapperTitleRepository>();
            return services;
        } 
    }
}
