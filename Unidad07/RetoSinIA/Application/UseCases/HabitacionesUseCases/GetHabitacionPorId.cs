using Application.Interfaces.Habitaciones;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.HabitacionesUseCases
{
    /// <summary>Obtiene un tipo de habitación por identificador.</summary>
    public class GetHabitacionPorId : IGetHabitacionPorId
    {
        private readonly IRepositorioTipoHabitacion _repositorio;

        public GetHabitacionPorId(IRepositorioTipoHabitacion repositorio)
        {
            _repositorio = repositorio;
        }

        /// <summary>Ejecuta la búsqueda por identificador.</summary>
        public TipoHabitacion? Execute(int idBuscada) => _repositorio.GetHabitacionPorId(idBuscada);
    }
}
