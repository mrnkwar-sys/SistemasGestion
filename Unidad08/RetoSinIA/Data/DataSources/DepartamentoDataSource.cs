using System;
using System.Collections.Generic;
using System.Text;
using Data.Interfaces;
using Domain.Entities;

namespace Data.DataSources
{
    public class DepartamentoDataSource : IDataSourceDepartamentos
    {
        private readonly List<Departamento> _listaDepartamentos = [
            new Departamento(1, "Informática"),
            new Departamento(2, "Educación Plástica y Visual"),
            new Departamento(3, "Música"),
            new Departamento(4, "Matemáticas"),
            new Departamento(5, "Biología y Geología"),
            new Departamento(6, "Economía"),
            new Departamento(7, "Geografía e Historia"),
            new Departamento(8, "Física y Química"),
            new Departamento(9, "Lengua Castellana y Literatura"),
            new Departamento(10, "Lenguas Extranjeras"),
            new Departamento(11, "Educación Física"),
            new Departamento(12, "Tecnología"),
            new Departamento(13, "Filosofía"),
            ];

        public List<Departamento> GetDepartamentos()
        {
            return _listaDepartamentos;
        }
    }
}
