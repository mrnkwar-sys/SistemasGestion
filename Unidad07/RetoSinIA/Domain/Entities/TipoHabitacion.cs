namespace Domain.Entities
{
    /// <summary>
    /// Describe un tipo de habitación disponible en el sistema.
    /// </summary>
    public class TipoHabitacion
    {
        public int Id { get; }
        public string Tipo { get; set; } = string.Empty;

        public TipoHabitacion()
        {
        }

        public TipoHabitacion(int id, string tipo)
        {
            Id = id;
            Tipo = tipo;
        }
    }
}
