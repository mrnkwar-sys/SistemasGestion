using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Data.Interfaces
{
    public interface IDataSourceDepartamentos
    {
        /// <summary>
        /// Toma todos los departamentos registrados
        /// </summary>
        /// <returns>Lista completa con todos los departamentos</returns>
        public List<Departamento> GetDepartamentos();
    }
}
