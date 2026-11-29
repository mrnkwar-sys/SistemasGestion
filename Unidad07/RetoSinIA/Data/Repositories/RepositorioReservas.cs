using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    /// <summary>
    /// Implementación en memoria del repositorio de reservas.
    /// </summary>
    public class RepositorioReservas : IRepositorioReservas
    {
        private readonly List<Reserva> _reservas =
        [
            new Reserva(1, 1, 1, 3, true),
            new Reserva(2, 2, 2, 2, false),
            new Reserva(3, 3, 3, 5, true),
            new Reserva(4, 4, 4, 1, true),
            new Reserva(5, 5, 5, 4, false)
        ];

        /// <summary>Devuelve todas las reservas almacenadas.</summary>
        public Reserva[] GetReservas() => _reservas.ToArray();

        /// <summary>Busca una reserva por su identificador.</summary>
        public Reserva? GetReservaPorId(int idBuscada) =>
            _reservas.FirstOrDefault(reserva => reserva.Id == idBuscada);

        /// <summary>
        /// Actualiza los campos de una reserva existente y evita asignar un identificador que pertenezca a otra reserva.
        /// </summary>
        public bool ActualizarReserva(int idBuscada, Reserva reservaParaActualizar)
        {
            var posicion = _reservas.FindIndex(reserva => reserva.Id == idBuscada);
            if (posicion < 0)
                return false;

            if (reservaParaActualizar.Id != idBuscada &&
                _reservas.Any(reserva => reserva.Id == reservaParaActualizar.Id))
                return false;

            _reservas[posicion] = reservaParaActualizar;
            return true;
        }
    }
}
