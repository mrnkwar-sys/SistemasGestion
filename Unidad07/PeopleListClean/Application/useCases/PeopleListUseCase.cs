using System;
using System.Collections.Generic;
using System.Text;
using Application.interfacesUseCases;
using Domain.Interfaces;
using Domain.Entities;

namespace Application.useCases
{
    public class PeopleListUseCase : IPeopleListUseCase
    {
        private readonly IPeopleRepository _peopleListRepository;

        public PeopleListUseCase(IPeopleRepository peopleListRepository)
        {
            _peopleListRepository = peopleListRepository;
        }

        /// <summary>
        /// Función que devuelve un listado completo de personas aplicando las reglas de negocio necesarias
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<Persona> getPeopleList()
        {
            return _peopleListRepository.getListPeopleRep();
        }
    }
}
