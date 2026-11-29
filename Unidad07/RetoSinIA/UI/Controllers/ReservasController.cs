using Application.Dtos;
using Application.Interfaces.Reservas;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    /// <summary>
    /// Controlador MVC que conecta las vistas de reservas con los casos de uso de Application.
    /// </summary>
    public class ReservasController : Controller
    {
        private readonly IGetReservasCompleto _getReservasCompleto;
        private readonly IGetReservaConNombreClienteDTO _getReservas;
        private readonly IGetReservaConNombreClienteDTOPorId _getReservaPorId;
        private readonly IGetReservaPorId _getReservaEntidadPorId;
        private readonly IReservaConListaTipoHabitacionesDTO _getReservaParaEditar;
        private readonly IActualizarReservar _actualizarReserva;

        public ReservasController(
            IGetReservasCompleto getReservasCompleto,
            IGetReservaConNombreClienteDTO getReservas,
            IGetReservaConNombreClienteDTOPorId getReservaPorId,
            IGetReservaPorId getReservaEntidadPorId,
            IReservaConListaTipoHabitacionesDTO getReservaParaEditar,
            IActualizarReservar actualizarReserva)
        {
            _getReservasCompleto = getReservasCompleto;
            _getReservas = getReservas;
            _getReservaPorId = getReservaPorId;
            _getReservaEntidadPorId = getReservaEntidadPorId;
            _getReservaParaEditar = getReservaParaEditar;
            _actualizarReserva = actualizarReserva;
        }

        /// <summary>Muestra el listado de reservas mediante DTO preparados para la vista.</summary>
        public IActionResult Index()
        {
            ViewBag.FechaActual = DateTime.Now.ToLongDateString();
            return View(_getReservas.Execute());
        }

        /// <summary>Muestra los detalles de una reserva buscada por identificador.</summary>
        public IActionResult Detalles(int id)
        {
            var reserva = _getReservaPorId.Execute(id);
            if (reserva == null)
                return NotFound();

            return View(reserva);
        }

        /// <summary>Carga una reserva y el desplegable de tipos de habitación para editarla.</summary>
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var reserva = _getReservaParaEditar.Execute(id);
            if (reserva == null)
                return NotFound();

            return View(reserva);
        }

        /// <summary>Recibe el formulario de edición y actualiza la reserva si existen los datos.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(ReservaConListaTipoHabitacionesDTO reservaEditada)
        {
            var reservaActual = _getReservaEntidadPorId.Execute(reservaEditada.IdReserva);
            if (reservaActual == null)
                return NotFound();

            var reserva = new Reserva(
                reservaEditada.IdReserva,
                reservaActual.IdCliente,
                reservaEditada.IdTipoHabitacion,
                reservaEditada.NumeroNoches,
                reservaEditada.EstadoReserva.Equals("Confirmada", StringComparison.OrdinalIgnoreCase));

            if (!_actualizarReserva.Execute(reservaEditada.IdReserva, reserva))
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}
