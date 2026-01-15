    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Obligatorio.LogicaNegocio.V.O.Usuario;

namespace Obligatorio.LogicaNegocio.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public Email? Email { get; set; }
        public Contraseña? Contraseña { get; set; }
        public bool Administrador { get; set; } 
        public Usuario() { }
        public Usuario(int id, Email? email, Contraseña? contraseña)
        {
            Id = id;
            Email = email;
            Contraseña = contraseña;
        }
    }
}
