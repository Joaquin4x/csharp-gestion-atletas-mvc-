using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.V.O.Usuario;
using Obligatorio.Compartido.Dtos.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.Compartido.Dtos.Mappers
{
    public class UsuarioMapper
    {
        public static Usuario FromDto(UsuarioAltaDto usuario)
        {
            return new Usuario(usuario.Id,
                               new Email(usuario.Email),
                               new Contraseña(usuario.Contraseña));
        }

        public static UsuarioAltaDto ToDto(Usuario usuario)
        {
            return new UsuarioAltaDto(usuario.Id,
                                      usuario.Email.Value,
                                      usuario.Contraseña.Value);
        }
        public static IEnumerable<UsuarioListarDto> ToListaDto(IEnumerable<Usuario> usuarios)
        {

            List<UsuarioListarDto> dtos = new List<UsuarioListarDto>();
            foreach (Usuario item in usuarios)
            {
                dtos.Add(new UsuarioListarDto(
                    item.Id,
                    item.Email.Value,
                    item.Contraseña.Value));
            }
            return dtos;
        }
    }
}
