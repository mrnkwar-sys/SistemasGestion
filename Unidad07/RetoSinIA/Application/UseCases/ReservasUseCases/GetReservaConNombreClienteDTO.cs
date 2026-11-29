using Application.Dtos;
using Application.Interfaces.Reservas;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.ReservasUseCases
{
    /// <summary>Compone datos de reservas, clientes y tipos de habitación para presentarlos en una vista.</summary>
    public class GetReservaConNombreClienteDTO : IGetReservaConNombreClienteDTO
    {
        private readonly IRepositorioReservas _reservas;
        private readonly IRepositorioClientes _clientes;
        private readonly IRepositorioTipoHabitacion _tipos;

        public GetReservaConNombreClienteDTO(IRepositorioReservas reservas, IRepositorioClientes clientes, IRepositorioTipoHabitacion tipos)
        {
            _reservas = reservas;
            _clientes = clientes;
            _tipos = tipos;
        }

        /// <summary>Recorre todas las reservas y crea un DTO con el nombre del cliente y el tipo de habitación.</summary>
        public ReservaConNombreClienteDTO[] Execute()
        {
            return _reservas.GetReservas()
                .Select(reserva =>
                {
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
                })
                .ToArray();
        }
    }
}
