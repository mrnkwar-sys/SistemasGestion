using Application.Dtos;

namespace Application.Interfaces.Reservas
{
    /// <summary>Construye el DTO completo para todas las reservas.</summary>
    public interface IGetReservaConNombreClienteDTO
    {
        ReservaConNombreClienteDTO[] Execute();
    }
}
