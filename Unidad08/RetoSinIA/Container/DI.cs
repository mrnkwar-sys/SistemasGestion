using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using Application.UseCases.Classes;
using Application.UseCases.Interfaces;
using Data.DataSources;
using Data.Interfaces;
using Data.Repositories;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Container
{
    public static class DI
    {
        public static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IRepositoryDepartamentos, RepositoryDepartamentos>();
            services.AddScoped<IRepositoryGrupos, RepositoryGrupos>();
            services.AddScoped<IUseCaseComunicarIncidenciaDTO, UseCaseComunicarIncidenciaDTO>();
            services.AddScoped<IUseCaseConfirmarIncidenciaDTO, UseCaseConfirmarIncidenciaDTO>();
            services.AddScoped<IDataSourceDepartamentos, DepartamentoDataSource>();
            services.AddScoped<IDataSourceGrupos, GrupoDataSource>();

            return services;
        }
    }
}
