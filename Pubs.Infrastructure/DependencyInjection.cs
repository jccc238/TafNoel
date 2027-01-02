using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pubs.Application.Authors;
using Pubs.Application.Titles;
using Pubs.Application.Sales;
using Pubs.Infrastructure.Authors;
using Pubs.Infrastructure.Options;
using Pubs.Infrastructure.Titles;
using Pubs.Infrastructure.Sales;

namespace Pubs.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<DatabaseOptions> (configuration.GetSection(DatabaseOptions.SectionName));
            services.AddScoped<ITitleRepository, DapperTitleRepository>();
            services.AddScoped<IAuthorRepository, DapperAuthorRepository>();
            services.AddScoped<ISaleRepository, DapperSaleRepository>();
            return services;
        } 
    }
}
