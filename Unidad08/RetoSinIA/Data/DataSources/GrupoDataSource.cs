using System;
using System.Collections.Generic;
using System.Text;
using Data.Interfaces;
using Domain.Entities;

namespace Data.DataSources
{
    public class GrupoDataSource : IDataSourceGrupos
    {
        private readonly List<Grupo> _listaGrupos = [
            new Grupo(1, "1º ESO"),
            new Grupo(2, "2º ESO"),
            new Grupo(3, "3º ESO"),
            new Grupo(4, "4º ESO"),
            new Grupo(5, "1º BACHILLERATO"),
            new Grupo(6, "2º BACHILLERATO"),
            new Grupo(6, "1º DAM"),
            new Grupo(6, "2º DAM"),
        ];

        public List<Grupo> GetGrupos()
        {
            return _listaGrupos;
        }
    }
}
