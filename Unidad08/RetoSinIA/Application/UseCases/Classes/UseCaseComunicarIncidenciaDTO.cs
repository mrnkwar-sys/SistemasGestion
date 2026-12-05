using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using Application.UseCases.Interfaces;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.Classes
{
    public class UseCaseComunicarIncidenciaDTO : IUseCaseComunicarIncidenciaDTO
    {
        private readonly IRepositoryDepartamentos _repositoryDepartamentos;
        private readonly IRepositoryGrupos _repositoryGrupos;

        public UseCaseComunicarIncidenciaDTO(
            IRepositoryDepartamentos repositoryDepartamentos,
            IRepositoryGrupos repositoryGrupos
            )
        {
            _repositoryDepartamentos = repositoryDepartamentos;
            _repositoryGrupos = repositoryGrupos;
        }

        public ComunicarIncidenciaDTO Execute(ComunicarIncidenciaDTO? dto = null)
        {
            if (dto != null)
            {
                if (dto.TipoUsuario == "Profesor")
                {
                    dto.ListaDepartamentos = _repositoryDepartamentos.GetAllDepartamentos();
                    dto.ListaGrupos = null;
                }
                else if (dto.TipoUsuario == "Alumno")
                {
                    dto.ListaGrupos = _repositoryGrupos.GetAllGrupos();
                    dto.ListaDepartamentos = null;
                }

                return dto;
            } else
            {
                return new ComunicarIncidenciaDTO();
            }
        }
    }
}
