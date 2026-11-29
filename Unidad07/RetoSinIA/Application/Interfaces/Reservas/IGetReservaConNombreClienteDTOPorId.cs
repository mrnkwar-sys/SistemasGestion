using Application.Dtos;

namespace Application.Interfaces.Reservas
{
    /// <summary>Construye el DTO completo de una reserva por identificador.</summary>
    public interface IGetReservaConNombreClienteDTOPorId
    {
        ReservaConNombreClienteDTO? Execute(int idBuscada);
    }
}
