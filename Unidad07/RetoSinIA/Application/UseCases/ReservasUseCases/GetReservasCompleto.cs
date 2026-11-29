using Application.Interfaces.Reservas;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.ReservasUseCases
{
    /// <summary>Caso de uso que delega al repositorio la obtención de todas las reservas.</summary>
    public class GetReservasCompleto : IGetReservasCompleto
    {
        private readonly IRepositorioReservas _repositorioReservas;

        public GetReservasCompleto(IRepositorioReservas repositorioReservas)
        {
            _repositorioReservas = repositorioReservas;
        }

        /// <summary>Ejecuta la consulta y devuelve todas las reservas.</summary>
        public Reserva[] Execute() => _repositorioReservas.GetReservas();
    }
}
