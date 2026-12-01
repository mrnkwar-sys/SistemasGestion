using Domain.Entities;

namespace Application.DTOs
{
    /// <summary>Agrupa los datos que la vista necesita para mostrar y seleccionar misiones.</summary>
    public class MisionesDTO
    {
        public List<Mision> ListadoMisiones { get; }
        public int? MisionSeleccionadaId { get; }
        public Mision? MisionSeleccionada { get; }
        public bool EsDescanso { get; }
        public string MensajeDescanso { get; }

        /// <summary>Crea el modelo de presentación para el listado, la selección o el descanso.</summary>
        public MisionesDTO(
            List<Mision> listadoMisiones,
            int? misionSeleccionadaId,
            Mision? misionSeleccionada,
            bool esDescanso,
            string mensajeDescanso)
        {
            ListadoMisiones = listadoMisiones;
            MisionSeleccionadaId = misionSeleccionadaId;
            MisionSeleccionada = misionSeleccionada;
            EsDescanso = esDescanso;
            MensajeDescanso = mensajeDescanso;
        }
    }
}
