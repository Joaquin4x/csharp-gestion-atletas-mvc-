using Obligatorio.Compartido.Dtos.Mappers;
using Obligatorio.Compartido.Dtos.Usuarios;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;
using Obligatorio.LogicaNegocio.InterfacesRepositorios;

namespace Obligatorio.LogicaAplicacion.CasoUso.UsuariosCU
{
    public class AltaUsuario : IAlta<UsuarioAltaDto>
    {
        IRepositorioUsuario _repositorio;
        public AltaUsuario(IRepositorioUsuario _repositorio)
        {
            _repositorio = _repositorio;
        }
        public void Ejecutar(UsuarioAltaDto usuario)
        {
            _repositorio.Add(UsuarioMapper.FromDto(usuario));
        }
    }
}
