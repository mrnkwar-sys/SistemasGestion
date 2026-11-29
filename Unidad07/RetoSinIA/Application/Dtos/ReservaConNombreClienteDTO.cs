namespace Application.Dtos
{
    /// <summary>
    /// Datos preparados para mostrar una reserva completa en el listado o detalle.
    /// </summary>
    public class ReservaConNombreClienteDTO
    {
        public int IdReserva { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string ApellidoCliente { get; set; } = string.Empty;
        public string TipoHabitacion { get; set; } = string.Empty;
        public string EstadoReserva { get; set; } = string.Empty;
        public int NumeroNoches { get; set; }
    }
}
