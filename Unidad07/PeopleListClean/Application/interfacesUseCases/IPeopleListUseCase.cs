using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Application.interfacesUseCases
{
    public interface IPeopleListUseCase
    {
        public List<Persona> getPeopleList();
    }
}
