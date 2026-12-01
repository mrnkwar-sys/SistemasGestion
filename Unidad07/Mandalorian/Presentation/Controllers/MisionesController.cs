using Application.DTOs;
using Application.Interfaces.Misiones;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models;
using System.Diagnostics;

namespace Presentation.Controllers
{
    /// <summary>Atiende las solicitudes web relacionadas con el listado y los detalles de misiones.</summary>
    public class MisionesController : Controller
    {
        private readonly IGetMisionesYDetallesUseCase _getMisionesYDetallesUseCase;

        /// <summary>Construye el controlador con el caso de uso de misiones.</summary>
        public MisionesController(IGetMisionesYDetallesUseCase getMisionesYDetallesUseCase)
        {
            _getMisionesYDetallesUseCase = getMisionesYDetallesUseCase;
        }

        /// <summary>Carga el desplegable inicial o el mensaje de descanso.</summary>
        [HttpGet]
        public IActionResult Index()
        {
            return View(_getMisionesYDetallesUseCase.Execute(null));
        }

        /// <summary>Devuelve el listado con los detalles de la misión seleccionada.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(int? misionSeleccionadaId)
        {
            return View(_getMisionesYDetallesUseCase.Execute(misionSeleccionadaId));
        }

        /// <summary>Muestra la página de error estándar si falla el procesamiento de una solicitud.</summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
