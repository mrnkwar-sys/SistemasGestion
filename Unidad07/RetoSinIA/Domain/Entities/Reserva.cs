using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    /// <summary>
    /// Representa una reserva y guarda las relaciones mediante identificadores de cliente y tipo de habitación.
    /// </summary>
    public class Reserva
    {
        public int Id { get; }
        public int IdCliente { get; set; }
        public int IdTipoHabitacion { get; set; }
        public int NumNoches { get; set; }
        public bool EstadoReserva { get; set; }

        public Reserva()
        {
        }

        public Reserva(int id, int idCliente, int idTipoHabitacion, int numNoches, bool estadoReserva)
        {
            Id = id;
            IdCliente = idCliente;
            IdTipoHabitacion = idTipoHabitacion;
            NumNoches = numNoches;
            EstadoReserva = estadoReserva;
        }
    }
}
