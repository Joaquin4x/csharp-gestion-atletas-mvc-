using Microsoft.AspNetCore.Mvc;
using Obligatorio.Compartido.Dtos.Atletas;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;

namespace Obligatorio.WebMvc.Controllers
{
    public class AtletaController : Controller
    {
        IListar<AtletaListarDto> _listar;

        public AtletaController(
           IListar<AtletaListarDto> listar
           )
        {
            _listar = listar;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(_listar.Ejecutar());
        }

    }
}
