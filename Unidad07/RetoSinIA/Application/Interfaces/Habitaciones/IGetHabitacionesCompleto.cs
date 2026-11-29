using Domain.Entities;

namespace Application.Interfaces.Habitaciones
{
    /// <summary>Obtiene todos los tipos de habitación.</summary>
    public interface IGetHabitacionesCompleto
    {
        TipoHabitacion[] Execute();
    }
}
