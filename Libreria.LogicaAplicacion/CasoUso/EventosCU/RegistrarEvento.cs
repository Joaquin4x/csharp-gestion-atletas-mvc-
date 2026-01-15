using Obligatorio.Compartido.Dtos.Eventos;
using Obligatorio.LogicaNegocio.InterfacesCasoUso;

namespace Obligatorio.LogicaAplicacion.CasoUso.EventosCU
{
    public record RegistrarEvento : IAlta<EventoRegistroDto>
    {
        public void Ejecutar(EventoRegistroDto obj)
        {
            throw new NotImplementedException();
        }
    }
}
