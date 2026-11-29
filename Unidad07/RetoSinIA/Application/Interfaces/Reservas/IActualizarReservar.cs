using Domain.Entities;

namespace Application.Interfaces.Reservas
{
    /// <summary>Actualiza una reserva existente.</summary>
    public interface IActualizarReservar
    {
        bool Execute(int idBuscada, Reserva reservaParaActualizar);
    }
}
