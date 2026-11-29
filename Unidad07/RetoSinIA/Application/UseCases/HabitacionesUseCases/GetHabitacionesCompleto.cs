using Application.Interfaces.Habitaciones;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.HabitacionesUseCases
{
    /// <summary>Obtiene todos los tipos de habitación desde el repositorio.</summary>
    public class GetHabitacionesCompleto : IGetHabitacionesCompleto
    {
        private readonly IRepositorioTipoHabitacion _repositorio;

        public GetHabitacionesCompleto(IRepositorioTipoHabitacion repositorio)
        {
            _repositorio = repositorio;
        }

        /// <summary>Ejecuta la consulta completa de tipos de habitación.</summary>
        public TipoHabitacion[] Execute() => _repositorio.GetTipoHabitaciones();
    }
}
