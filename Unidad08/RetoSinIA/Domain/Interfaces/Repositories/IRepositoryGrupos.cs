using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    public interface IRepositoryGrupos
    {
        /// <summary>
        /// Toma todos los grupos procedentes del data source
        /// </summary>
        /// <returns>Lista completa de grupos</returns>
        public List<Grupo> GetAllGrupos();
    }
}
