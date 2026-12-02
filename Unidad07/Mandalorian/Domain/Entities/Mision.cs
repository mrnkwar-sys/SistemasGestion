namespace Domain.Entities
{
    public class Mision
    {
        public int Id { get; }
        public string Titulo { get; }
        public string Descripcion { get; }
        public int Recompensa { get; }

        public Mision(int id, string titulo, string descripcion, int recompensa)
        {
            Id = id;
            Titulo = titulo;
            Descripcion = descripcion;
            Recompensa = recompensa;
        }
    }
}
