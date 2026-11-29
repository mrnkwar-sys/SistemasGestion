using Application.Interfaces.Clientes;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.ClientesUseCases
{
    /// <summary>Obtiene un cliente por identificador desde el repositorio.</summary>
    public class GetClientePorId : IGetClientePorId
    {
        private readonly IRepositorioClientes _repositorio;

        public GetClientePorId(IRepositorioClientes repositorio)
        {
            _repositorio = repositorio;
        }

        /// <summary>Ejecuta la búsqueda del cliente solicitado.</summary>
        public Cliente? Execute(int idBuscada) => _repositorio.GetClientePorId(idBuscada);
    }
}
