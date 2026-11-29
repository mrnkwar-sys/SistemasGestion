using Domain.Entities;

namespace Application.Interfaces.Reservas
{
    /// <summary>Obtiene una reserva por identificador.</summary>
    public interface IGetReservaPorId
    {
        Reserva? Execute(int idBuscada);
    }
}
