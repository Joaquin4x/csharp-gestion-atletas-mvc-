using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Obligatorio.LogicaNegocio.V.O.Evento;

namespace Obligatorio.LogicaNegocio.Entidades
{
    public class Evento
    {
        public int Id { get; set; }
        public FechaInicio? FechaInicio{ get; set; }
        public FechaFin? FechaFin { get; set; }
        public Puntos? Puntos { get; set; }
        public List<Atleta> Atletas { get; set; }
        public Disciplina? Disciplina { get; set; }
        public Prueba Prueba { get; set; }

    }
}
