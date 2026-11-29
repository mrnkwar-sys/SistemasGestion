using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    /// <summary>
    /// Acceso de datos relacionado con los clientes.
    /// </summary>
    public interface IRepositorioClientes
    {
        /// <summary>Busca y devuelve un cliente por su identificador.</summary>
        Cliente? GetClientePorId(int idBuscada);
    }
}
