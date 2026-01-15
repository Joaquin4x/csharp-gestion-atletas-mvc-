using Obligatorio.Compartido.Dtos.Disciplinas;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;

namespace Obligatorio.LogicaAplicacion.CasoUso.DisciplinasCU
{
    public record RegistrarDisciplina : IAlta<DisciplinaRegistroDto>
    {
        public void Ejecutar(DisciplinaRegistroDto obj)
        {
            throw new NotImplementedException();
        }
    }
}
