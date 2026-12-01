namespace Domain.Entities
{
    /// <summary>Representa una misión de La Nueva República.</summary>
    public class Mision
    {
        public int Id { get; }
        public string Titulo { get; }
        public string Descripcion { get; }
        public int Recompensa { get; }

        /// <summary>Crea una misión con sus datos inmutables.</summary>
        public Mision(int id, string titulo, string descripcion, int recompensa)
        {
            Id = id;
            Titulo = titulo;
            Descripcion = descripcion;
            Recompensa = recompensa;
        }
    }
}
