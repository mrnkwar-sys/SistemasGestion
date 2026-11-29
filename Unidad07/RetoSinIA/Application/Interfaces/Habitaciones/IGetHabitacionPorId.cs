using Domain.Entities;

namespace Application.Interfaces.Habitaciones
{
    /// <summary>Obtiene un tipo de habitación por identificador.</summary>
    public interface IGetHabitacionPorId
    {
        TipoHabitacion? Execute(int idBuscada);
    }
}
