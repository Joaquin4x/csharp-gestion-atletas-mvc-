using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Obligatorio.LogicaNegocio.V.O.Participante;

namespace Obligatorio.LogicaNegocio.Entidades
{
    public class Participante
    {
        public int Id { get; set; }
        public Atleta? Atleta { get; set; }
        public Punto? Puntos { get; set; }
    }
}
