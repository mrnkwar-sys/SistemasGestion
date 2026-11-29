using Application.Interfaces.Reservas;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.ReservasUseCases
{
    /// <summary>Busca una reserva delegando la consulta al repositorio.</summary>
    public class GetReservaPorId : IGetReservaPorId
    {
        private readonly IRepositorioReservas _repositorioReservas;

        public GetReservaPorId(IRepositorioReservas repositorioReservas)
        {
            _repositorioReservas = repositorioReservas;
        }

        /// <summary>Ejecuta la búsqueda por el identificador solicitado.</summary>
        public Reserva? Execute(int idBuscada) => _repositorioReservas.GetReservaPorId(idBuscada);
    }
}
