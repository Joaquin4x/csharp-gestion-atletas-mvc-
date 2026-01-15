using Obligatorio.Compartido.Dtos.Disciplinas;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;

namespace Obligatorio.LogicaAplicacion.CasoUso.DisciplinasCU
{
    public record ListarDisciplina : IListar<DisciplinaListarDto>
    {
        public IEnumerable<DisciplinaListarDto> Ejecutar()
        {
            throw new NotImplementedException();
        }
    }
}
