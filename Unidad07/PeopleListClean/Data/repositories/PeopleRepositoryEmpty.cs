using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.repositories
{
    public class PeopleRepositoryEmpty : IPeopleRepository
    {
        /// <summary>
        /// Devuelve una lista vacía de personas
        /// </summary>
        /// <returns></returns>
        public List<Persona> getPeopleListRep()
        {
            return new List<Persona>();
        }
    }
}
