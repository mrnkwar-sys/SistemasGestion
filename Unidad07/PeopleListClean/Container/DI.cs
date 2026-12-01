using System;
using System.Collections.Generic;
using System.Text;
using Application.interfacesUseCases;
using Application.useCases;
using Data.repositories;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Container
{
    public static class DI
    {
        public static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPeopleListUseCase, PeopleListUseCase>();
            services.AddScoped<IPeopleRepository, PeopleRepository>();

            return services;
        }
    }
}
