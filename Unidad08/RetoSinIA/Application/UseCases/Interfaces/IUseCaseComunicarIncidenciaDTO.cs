using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;

namespace Application.UseCases.Interfaces
{
    public interface IUseCaseComunicarIncidenciaDTO
    {
        /// <summary>
        /// Muestra la vista con el formulario y rellena el desplegable según el tipo de usuario
        /// </summary>
        /// <param name="dto">DTO una vez elegido el tipoUsuario</param>
        /// <returns>El mismo DTO actualizado</returns>
        public ComunicarIncidenciaDTO Execute(ComunicarIncidenciaDTO? dto = null);
    }
}
