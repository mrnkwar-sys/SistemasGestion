using Application.DTOs;
using Application.Interfaces.Misiones;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.MisionesUseCases
{
    /// <summary>Prepara el listado y los detalles de misiones respetando el horario de descanso.</summary>
    public class GetMisionesYDetallesUseCase : IGetMisionesYDetallesUseCase
    {
        private readonly IMisionesRepository _repositorio;

        /// <summary>Construye el caso de uso con el repositorio de misiones.</summary>
        public GetMisionesYDetallesUseCase(IMisionesRepository repositorio)
        {
            _repositorio = repositorio;
        }

        /// <summary>Devuelve un DTO de descanso antes de las 8:00 o los datos de las misiones durante el día.</summary>
        public MisionesDTO Execute(int? id)
        {
            if (DateTime.Now.Hour < 8)
            {
                return new MisionesDTO(
                    new List<Domain.Entities.Mision>(),
                    id,
                    null,
                    true,
                    "Debes descansar. Vuelve a intentarlo mañana a las 8:00.");
            }

            var listadoMisiones = _repositorio.GetMisiones();
            var misionSeleccionada = id.HasValue
                ? _repositorio.GetMisionPorId(id.Value)
                : null;

            return new MisionesDTO(listadoMisiones, id, misionSeleccionada, false, string.Empty);
        }
    }
}
