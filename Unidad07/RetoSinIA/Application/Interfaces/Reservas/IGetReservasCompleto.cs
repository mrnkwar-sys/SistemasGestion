using Domain.Entities;

namespace Application.Interfaces.Reservas
{
    /// <summary>Obtiene el listado completo de reservas sin datos relacionados.</summary>
    public interface IGetReservasCompleto
    {
        Reserva[] Execute();
    }
}
