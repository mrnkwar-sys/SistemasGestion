using System.Diagnostics;
using Application.Dtos;
using Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;
using UI.Models;

namespace UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUseCaseComunicarIncidenciaDTO _useCaseComunicarIncidenciaDTO;
        private readonly IUseCaseConfirmarIncidenciaDTO _useCaseConfirmarIncidenciaDTO;

        public HomeController(
            IUseCaseConfirmarIncidenciaDTO useCaseConfirmarIncidenciaDTO, 
            IUseCaseComunicarIncidenciaDTO useCaseComunicarIncidenciaDTO)
        {
            _useCaseComunicarIncidenciaDTO = useCaseComunicarIncidenciaDTO;
            _useCaseConfirmarIncidenciaDTO = useCaseConfirmarIncidenciaDTO;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ComunicarIncidenciaDTO comunicarDTO = _useCaseComunicarIncidenciaDTO.Execute();

            return View(comunicarDTO);
        }

        [HttpPost]
        public IActionResult Index(ComunicarIncidenciaDTO dto)
        {
            ComunicarIncidenciaDTO comunicarDTO = _useCaseComunicarIncidenciaDTO.Execute(dto);

            return View(comunicarDTO);
        }

        [HttpPost]
        public IActionResult Confirmacion(ComunicarIncidenciaDTO dto)
        {
            ConfirmarIncidenciaDTO confirmarDTO = _useCaseConfirmarIncidenciaDTO.Execute(dto);

            return View(confirmarDTO);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
