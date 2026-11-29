using Domain.Entities;

namespace Application.Interfaces.Clientes
{
    /// <summary>Obtiene un cliente por identificador.</summary>
    public interface IGetClientePorId
    {
        Cliente? Execute(int idBuscada);
    }
}
