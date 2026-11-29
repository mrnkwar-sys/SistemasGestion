using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    /// <summary>
    /// Acceso de datos relacionado con los tipos de habitación.
    /// </summary>
    public interface IRepositorioTipoHabitacion
    {
        /// <summary>Devuelve todos los tipos de habitación disponibles.</summary>
        TipoHabitacion[] GetTipoHabitaciones();

        /// <summary>Busca un tipo de habitación por su identificador.</summary>
        TipoHabitacion? GetHabitacionPorId(int idBuscada);
    }
}
