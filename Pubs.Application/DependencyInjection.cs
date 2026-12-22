using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Pubs.Application.Titles;


namespace Pubs.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<GetTitlesUseCase>();
            services.AddScoped<GetTitleDetailsUseCase>();
            return services;
        }
    }
}
