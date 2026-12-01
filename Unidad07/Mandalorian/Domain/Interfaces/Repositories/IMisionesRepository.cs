using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    /// <summary>Define el acceso a las misiones.</summary>
    public interface IMisionesRepository
    {
        /// <summary>Devuelve todas las misiones disponibles.</summary>
        List<Mision> GetMisiones();

        /// <summary>Busca una misión por su Id o devuelve null si no existe.</summary>
        Mision? GetMisionPorId(int id);
    }
}
