using Microsoft.AspNetCore.Mvc;

namespace Obligatorio.WebMvc.Controllers
{
    public class EventoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
