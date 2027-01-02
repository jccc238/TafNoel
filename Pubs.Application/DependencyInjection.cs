using Microsoft.Extensions.DependencyInjection;
using Pubs.Application.Authors;
using Pubs.Application.Titles;
using Pubs.Application.Sales;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;


namespace Pubs.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<GetTitlesUseCase>();
            services.AddScoped<GetTitleDetailsUseCase>();
            services.AddScoped<GetTitleAuthorsUseCase>();
            services.AddScoped<GetTitleSalesUseCase>();
            return services;
        }
    }
}
