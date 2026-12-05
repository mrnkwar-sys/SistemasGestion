using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Data.Interfaces
{
    public interface IDataSourceGrupos
    {
        /// <summary>
        /// Toma todos los grupos registrados
        /// </summary>
        /// <returns>Lista completa de todos los grupos</returns>
        public List<Grupo> GetGrupos();
    }
}
