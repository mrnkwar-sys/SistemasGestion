using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Departamento
    {
        public int Id { get; }
        public string Nombre { get; set; }

        public Departamento() { }

        public Departamento(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }
    }
}
