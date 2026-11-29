using Domain.Entities;

namespace Application.Dtos
{
    /// <summary>
    /// Datos necesarios para editar una reserva y mostrar sus opciones de habitación.
    /// </summary>
    public class ReservaConListaTipoHabitacionesDTO
    {
        public int IdReserva { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string ApellidoCliente { get; set; } = string.Empty;
        public int IdTipoHabitacion { get; set; }
        public string EstadoReserva { get; set; } = string.Empty;
        public int NumeroNoches { get; set; }
        public TipoHabitacion[] ListaHabitaciones { get; set; } = Array.Empty<TipoHabitacion>();
    }
}
