using Application.Dtos;
using Application.Interfaces.Reservas;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.ReservasUseCases
{
    /// <summary>Prepara el DTO de edición junto con la lista completa de tipos de habitación.</summary>
    public class ReservaConListaTipoHabitacionesDTOUseCase : IReservaConListaTipoHabitacionesDTO
    {
        private readonly IRepositorioReservas _reservas;
        private readonly IRepositorioClientes _clientes;
        private readonly IRepositorioTipoHabitacion _tipos;

        public ReservaConListaTipoHabitacionesDTOUseCase(IRepositorioReservas reservas, IRepositorioClientes clientes, IRepositorioTipoHabitacion tipos)
        {
            _reservas = reservas;
            _clientes = clientes;
            _tipos = tipos;
        }

        /// <summary>Obtiene la reserva, sus datos de cliente y todas las opciones de habitación.</summary>
        public Application.Dtos.ReservaConListaTipoHabitacionesDTO? Execute(int idBuscada)
        {
            var reserva = _reservas.GetReservaPorId(idBuscada);
            if (reserva == null)
                return null;

            var cliente = _clientes.GetClientePorId(reserva.IdCliente);
            return new Application.Dtos.ReservaConListaTipoHabitacionesDTO
            {
                IdReserva = reserva.Id,
                NombreCliente = cliente?.Nombre ?? "Desconocido",
                ApellidoCliente = cliente?.Apellidos ?? string.Empty,
                IdTipoHabitacion = reserva.IdTipoHabitacion,
                EstadoReserva = reserva.EstadoReserva ? "Confirmada" : "Pendiente",
                NumeroNoches = reserva.NumNoches,
                ListaHabitaciones = _tipos.GetTipoHabitaciones()
            };
        }
    }
}
