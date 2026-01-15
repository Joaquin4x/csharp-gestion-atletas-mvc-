using Microsoft.AspNetCore.Mvc;

namespace Obligatorio.WebMvc.Controllers
{
    public class DisciplinaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
