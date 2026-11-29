using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    /// <summary>
    /// Implementación en memoria del repositorio de tipos de habitación.
    /// </summary>
    public class RepositorioTipoHabitacion : IRepositorioTipoHabitacion
    {
        private readonly TipoHabitacion[] _tipos =
        [
            new TipoHabitacion(1, "Individual"),
            new TipoHabitacion(2, "Doble"),
            new TipoHabitacion(3, "Suite"),
            new TipoHabitacion(4, "Presidencial"),
            new TipoHabitacion(5, "Familiar")
        ];

        /// <summary>Devuelve todos los tipos disponibles.</summary>
        public TipoHabitacion[] GetTipoHabitaciones() => _tipos;

        /// <summary>Busca un tipo de habitación por identificador.</summary>
        public TipoHabitacion? GetHabitacionPorId(int idBuscada) =>
            _tipos.FirstOrDefault(tipo => tipo.Id == idBuscada);
    }
}
