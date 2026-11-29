using Application.Interfaces.Clientes;
using Application.Interfaces.Habitaciones;
using Application.Interfaces.Reservas;
using Application.UseCases.ClientesUseCases;
using Application.UseCases.HabitacionesUseCases;
using Application.UseCases.ReservasUseCases;
using Data.Repositories;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Container
{
    /// <summary>
    /// Configura las dependencias de acceso a datos y casos de uso del proyecto.
    /// </summary>
    public static class DI
    {
        /// <summary>Registra repositorios y casos de uso para que puedan ser inyectados por MVC.</summary>
        public static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IRepositorioReservas, RepositorioReservas>();
            services.AddScoped<IRepositorioClientes, RepositorioClientes>();
            services.AddScoped<IRepositorioTipoHabitacion, RepositorioTipoHabitacion>();

            services.AddScoped<IGetReservasCompleto, GetReservasCompleto>();
            services.AddScoped<IGetReservaPorId, GetReservaPorId>();
            services.AddScoped<IActualizarReservar, ActualizarReservar>();
            services.AddScoped<IGetReservaConNombreClienteDTO, GetReservaConNombreClienteDTO>();
            services.AddScoped<IGetReservaConNombreClienteDTOPorId, GetReservaConNombreClienteDTOPorId>();
            services.AddScoped<IReservaConListaTipoHabitacionesDTO, ReservaConListaTipoHabitacionesDTOUseCase>();
            services.AddScoped<IGetHabitacionesCompleto, GetHabitacionesCompleto>();
            services.AddScoped<IGetHabitacionPorId, GetHabitacionPorId>();
            services.AddScoped<IGetClientePorId, GetClientePorId>();

            return services;
        }
    }
}
