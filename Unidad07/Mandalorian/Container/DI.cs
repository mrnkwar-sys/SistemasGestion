using Application.Interfaces.Misiones;
using Application.UseCases.MisionesUseCases;
using Data.DataSources;
using Data.Repositories;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Container
{
    /// <summary>Registra las dependencias de datos y aplicación en el contenedor de servicios.</summary>
    public static class DI
    {
        /// <summary>Configura el origen de datos, el repositorio y el caso de uso de misiones.</summary>
        public static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<MisionesDataSource>();
            services.AddScoped<IMisionesRepository, MisionesRepository>();
            services.AddScoped<IGetMisionesYDetallesUseCase, GetMisionesYDetallesUseCase>();

            return services;
        }
    }
}
