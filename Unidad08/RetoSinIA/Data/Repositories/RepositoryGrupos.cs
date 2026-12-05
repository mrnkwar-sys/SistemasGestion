using System;
using System.Collections.Generic;
using System.Text;
using Data.Interfaces;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    public class RepositoryGrupos : IRepositoryGrupos
    {
        private readonly IDataSourceGrupos _dataSourceGrupos;

        public RepositoryGrupos(IDataSourceGrupos dataSourceGrupos)
        {
            _dataSourceGrupos = dataSourceGrupos;
        }

        public List<Grupo> GetAllGrupos()
        {
            return _dataSourceGrupos.GetGrupos();
        }
    }
}
