using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Application.Dtos
{
    public class ComunicarIncidenciaDTO
    {
        public string TipoUsuario { get; set; }
        public List<Grupo>? ListaGrupos { get; set; }
        public List<Departamento>? ListaDepartamentos { get; set; }
        public int SectorSeleccionado { get; set; }
        public string NombreEmisor { get; set; }
        public string ApellidosEmisor { get; set; }
        public string DescripcionIncidencia { get; set; }
    }
}
