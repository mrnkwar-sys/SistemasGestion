using System;
using System.Collections.Generic;
using System.Text;
using Data.Interfaces;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    public class RepositoryDepartamentos : IRepositoryDepartamentos
    {
        private readonly IDataSourceDepartamentos _dataSourceDepartamentos;

        public RepositoryDepartamentos(IDataSourceDepartamentos dataSourceDepartamentos)
        {
            _dataSourceDepartamentos = dataSourceDepartamentos;
        }

        public List<Departamento> GetAllDepartamentos()
        {
            return _dataSourceDepartamentos.GetDepartamentos();
        }
    }
}
