using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    /// <summary>
    /// Acceso de datos relacionado exclusivamente con las reservas.
    /// </summary>
    public interface IRepositorioReservas
    {
        /// <summary>Devuelve todas las reservas almacenadas.</summary>
        Reserva[] GetReservas();

        /// <summary>Busca y devuelve una reserva por su identificador.</summary>
        Reserva? GetReservaPorId(int idBuscada);

        /// <summary>Actualiza una reserva sin permitir que su identificador choque con otra reserva.</summary>
        bool ActualizarReserva(int idBuscada, Reserva reservaParaActualizar);
    }
}
