using Application.DTOs;

namespace Application.Interfaces.Misiones
{
    /// <summary>Obtiene el listado de misiones y, opcionalmente, una misión seleccionada.</summary>
    public interface IGetMisionesYDetallesUseCase
    {
        /// <summary>Devuelve el estado de presentación correspondiente a la selección y hora actuales.</summary>
        MisionesDTO Execute(int? id);
    }
}
