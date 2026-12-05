using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos
{
    public class ConfirmarIncidenciaDTO
    {
        public string TipoUsuario { get; }
        public string NombreCompletoEmisor { get; }
        public string NombreSector { get; }
        public string DescripcionIncidencia { get; }

        public ConfirmarIncidenciaDTO(
        string tipoUsuario,
        string nombreCompleto,
        string nombreSector,
        string descripcionIncidencia
        )
        {
            TipoUsuario = tipoUsuario;
            NombreCompletoEmisor = nombreCompleto;
            NombreSector = nombreSector;
            DescripcionIncidencia = descripcionIncidencia;
        }
    }
}
