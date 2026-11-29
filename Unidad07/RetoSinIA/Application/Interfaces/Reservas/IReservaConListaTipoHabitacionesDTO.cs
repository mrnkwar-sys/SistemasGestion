using Application.Dtos;

namespace Application.Interfaces.Reservas
{
    /// <summary>Construye el modelo necesario para editar una reserva.</summary>
    public interface IReservaConListaTipoHabitacionesDTO
    {
        ReservaConListaTipoHabitacionesDTO? Execute(int idBuscada);
    }
}
