using Application.Dtos;
using Application.Interfaces.Reservas;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.ReservasUseCases
{
    /// <summary>Compone el DTO detallado de una sola reserva.</summary>
    public class GetReservaConNombreClienteDTOPorId : IGetReservaConNombreClienteDTOPorId
    {
        private readonly IRepositorioReservas _reservas;
        private readonly IRepositorioClientes _clientes;
        private readonly IRepositorioTipoHabitacion _tipos;

        public GetReservaConNombreClienteDTOPorId(IRepositorioReservas reservas, IRepositorioClientes clientes, IRepositorioTipoHabitacion tipos)
        {
            _reservas = reservas;
            _clientes = clientes;
            _tipos = tipos;
        }

        /// <summary>Busca la reserva y combina sus datos relacionados para la presentación.</summary>
        public ReservaConNombreClienteDTO? Execute(int idBuscada)
        {
            var reserva = _reservas.GetReservaPorId(idBuscada);
            if (reserva == null)
                return null;

            var cliente = _clientes.GetClientePorId(reserva.IdCliente);
            var tipo = _tipos.GetHabitacionPorId(reserva.IdTipoHabitacion);

            return new ReservaConNombreClienteDTO
            {
                IdReserva = reserva.Id,
                NombreCliente = cliente?.Nombre ?? "Desconocido",
                ApellidoCliente = cliente?.Apellidos ?? string.Empty,
                TipoHabitacion = tipo?.Tipo ?? "Desconocido",
                EstadoReserva = reserva.EstadoReserva ? "Confirmada" : "Pendiente",
                NumeroNoches = reserva.NumNoches
            };
        }
    }
}
