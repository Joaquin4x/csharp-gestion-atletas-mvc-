using Obligatorio.LogicaNegocio.V.O.Disciplina;

namespace Obligatorio.LogicaNegocio.Entidades
{
    public class Disciplina
    {
        public int Id { get; set; }
        public NombreDisciplina? NombreDisciplina { get; set; }
        public Año? AñoIntegrado {  get; set; }
        public List<Participante> Participantes { get; set; }
        public Disciplina() { }
    }
}
