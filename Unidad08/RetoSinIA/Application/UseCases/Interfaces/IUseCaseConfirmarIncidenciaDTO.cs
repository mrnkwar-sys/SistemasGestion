using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;

namespace Application.UseCases.Interfaces
{
    public interface IUseCaseConfirmarIncidenciaDTO
    {
        /// <summary>
        /// Rellena el DTO con la información procedente de ComunicarIncidenciaDTO
        /// </summary>
        /// <param name="dto">El DTO con el tipo de usuario, nombre, grupo/departamento y descripción de la incidencia</param>
        /// <returns>ConfirmarIncidenciaDTO con los datos necesarios para la segunda vista</returns>
        public ConfirmarIncidenciaDTO Execute(ComunicarIncidenciaDTO dto);
    }
}
