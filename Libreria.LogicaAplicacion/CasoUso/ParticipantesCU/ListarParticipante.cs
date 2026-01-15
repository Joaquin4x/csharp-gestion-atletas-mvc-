using Obligatorio.Compartido.Dtos.Participantes;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;

namespace Obligatorio.LogicaAplicacion.CasoUso.ParticipantesCU
{
    public record ListarParticipante : IListar<ParticipanteListarDto>
    {
        public IEnumerable<ParticipanteListarDto> Ejecutar()
        {
            throw new NotImplementedException();
        }
    }
}
