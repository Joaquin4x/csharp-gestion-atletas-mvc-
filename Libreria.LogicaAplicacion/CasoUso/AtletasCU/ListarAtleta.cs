using Obligatorio.Compartido.Dtos.Atletas;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;

namespace Obligatorio.LogicaAplicacion.CasoUso.AtletasCU
{
    public record ListarAtleta : IListar<AtletaListarDto>
    {
        public IEnumerable<AtletaListarDto> Ejecutar()
        {
            throw new NotImplementedException();
        }
    }
}
