using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using Application.UseCases.Interfaces;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.Classes
{
    public class UseCaseConfirmarIncidenciaDTO : IUseCaseConfirmarIncidenciaDTO
    {
        private readonly IRepositoryDepartamentos _repositoryDepartamentos;
        private readonly IRepositoryGrupos _repositoryGrupos;

        public UseCaseConfirmarIncidenciaDTO(
            IRepositoryDepartamentos repositoryDepartamentos, 
            IRepositoryGrupos repositoryGrupos
            )
        {
            _repositoryDepartamentos = repositoryDepartamentos;
            _repositoryGrupos = repositoryGrupos;
        }

        public ConfirmarIncidenciaDTO Execute(ComunicarIncidenciaDTO dto)
        {
            string nombreCompleto = $"{dto.NombreEmisor} {dto.ApellidosEmisor}".Trim();
            string nombreSector = string.Empty;

            if (dto.TipoUsuario == "Alumno" && dto.SectorSeleccionado != null)
            {
                var grupo = _repositoryGrupos.GetAllGrupos().FirstOrDefault(g => g.Id == dto.SectorSeleccionado);

                if (grupo != null)
                {
                    nombreSector = grupo.Nombre;
                }
            } else if (dto.TipoUsuario == "Profesor" && dto.SectorSeleccionado != null)
            {
                var departamento = _repositoryDepartamentos.GetAllDepartamentos().FirstOrDefault(d => d.Id == dto.SectorSeleccionado);

                if (departamento != null)
                {
                    nombreSector = departamento.Nombre;
                }
            }

            return new ConfirmarIncidenciaDTO(dto.TipoUsuario, nombreCompleto, nombreSector, dto.DescripcionIncidencia);
        }
    }
}
