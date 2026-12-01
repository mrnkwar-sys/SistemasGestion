using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Persona
    {
        public int id { get; }
        public string name { get; set; }
        public string surname { get; set; }
        public DateTime birthDate { get; set; }
        public string address { get; set; }
        public string phoneNumber { get; set; }
        

        public Persona() { }

        public Persona(int Id, string Name, string Surname, DateTime BirthDate, string Address, string PhoneNumber)
        {
            Id = id;
            Name = name;
            Surname = surname;
            BirthDate = birthDate;
            Address = address;
            PhoneNumber = phoneNumber;
        }
    }
}
