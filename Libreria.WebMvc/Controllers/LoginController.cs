using Microsoft.AspNetCore.Mvc;

namespace Obligatorio.WebMvc.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string nombre, string contraseña)
        {
            //buscar usuario GetByEmail(UsuarioLoginDTo)
            //Guardo el Email

            HttpContext.Session.SetString("Email", unU.Email.Value);        
            Usuario unU = new Usuario("Email","Contraseña")
                
            if(unU != null or unU.Admin == true)
                return Redirect("/usuario/index");
            else
                return Redirect("/atleta/index");
            // si admin /usuario

            //return Redirect("/atleta");

        }
        //[HttpPost]
        //public IActionResult LogOut()
        //{

        //}
    }
}
