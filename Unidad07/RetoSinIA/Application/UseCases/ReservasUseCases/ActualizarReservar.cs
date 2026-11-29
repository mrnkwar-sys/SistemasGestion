using Application.Interfaces.Reservas;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.ReservasUseCases
{
    /// <summary>Actualiza una reserva existente mediante el repositorio.</summary>
    public class ActualizarReservar : IActualizarReservar
    {
        private readonly IRepositorioReservas _repositorioReservas;

        public ActualizarReservar(IRepositorioReservas repositorioReservas)
        {
            _repositorioReservas = repositorioReservas;
        }

        /// <summary>Ejecuta la actualización y devuelve si pudo completarse.</summary>
        public bool Execute(int idBuscada, Reserva reservaParaActualizar) =>
            _repositorioReservas.ActualizarReserva(idBuscada, reservaParaActualizar);
    }
}
