using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    /// <summary>
    /// Implementación en memoria del repositorio de clientes.
    /// </summary>
    public class RepositorioClientes : IRepositorioClientes
    {
        private readonly Cliente[] _clientes =
        [
            new Cliente(1, "Juan", "Pérez"),
            new Cliente(2, "María", "Gómez"),
            new Cliente(3, "Carlos", "López"),
            new Cliente(4, "Ana", "Martínez"),
            new Cliente(5, "Luis", "Rodríguez")
        ];

        /// <summary>Busca un cliente por identificador.</summary>
        public Cliente? GetClientePorId(int idBuscada) =>
            _clientes.FirstOrDefault(cliente => cliente.Id == idBuscada);
    }
}
