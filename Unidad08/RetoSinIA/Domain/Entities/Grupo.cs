using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Grupo
    {
        public int Id { get; }
        public string Nombre { get; set; }

        public Grupo() { }

        public Grupo(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }
    }
}
