using Obligatorio.Compartido.Dtos.Mappers;
using Obligatorio.Compartido.Dtos.Usuarios;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;
using Obligatorio.LogicaNegocio.InterfacesRepositorios;

namespace Obligatorio.LogicaAplicacion.CasoUso.UsuariosCU
{
    public record ListarUsuario : IListar<UsuarioListarDto>
    {
        IRepositorioUsuario _repositorio;
        public ListarUsuario(IRepositorioUsuario repositorio)
        {
            _repositorio = repositorio;
        }
        public IEnumerable<UsuarioListarDto> Ejecutar()
        {
            return UsuarioMapper.ToListaDto(_repositorio.GetAll());
        }
    }
}
