using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    public interface IRepositoryDepartamentos
    {
        /// <summary>
        /// Toma todos los departamentos procedentes del data source
        /// </summary>
        /// <returns>Lista completa de departamentos</returns>
        public List<Departamento> GetAllDepartamentos();
    }
}
