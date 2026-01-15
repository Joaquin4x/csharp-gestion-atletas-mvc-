using Obligatorio.WebMvc.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Obligatorio.Compartido.Dtos.Usuarios;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;
using Obligatorio.LogicaNegocio.Excepciones;
using Obligatorio.WebMvc.Filtros;

namespace Obligatorio.WebMvc.Controllers
{
    public class UsuarioController : Controller
    {
        IAlta<UsuarioAltaDto> _alta;
        IListar<UsuarioListarDto> _listar;

        public UsuarioController(
           IAlta<UsuarioAltaDto> alta,
           IListar<UsuarioListarDto> listar
           )
        {
            _alta = alta;
            _listar = listar;
        }

        [HttpGet]
        [Admin]

        public IActionResult Index()
        {
            return View(_listar.Ejecutar());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(UsuarioAltaDto usuario)
        {
            try 
            {
                _alta.Ejecutar(usuario);
                return RedirectToAction("Index");
            }
            catch (LogicaNegocioException ex)
            {
                ViewBag.Message = ex.Message;
            }
            return View(usuario);
                
        }
    }
}
