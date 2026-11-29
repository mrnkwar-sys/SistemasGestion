namespace Domain.Entities
{
    /// <summary>
    /// Representa los datos personales básicos de un cliente.
    /// </summary>
    public class Cliente
    {
        public int Id { get; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;

        public Cliente()
        {
        }

        public Cliente(int id, string nombre, string apellidos)
        {
            Id = id;
            Nombre = nombre;
            Apellidos = apellidos;
        }
    }
}
