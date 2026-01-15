using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Obligatorio.LogicaNegocio.V.O.Atleta;

namespace Obligatorio.LogicaNegocio.Entidades
{
    public class Atleta
    {
        public int Id { get; set; }
        public NombreAtleta? NombreAtleta { get; set; }
        public Sexo? Sexo { get; set; }
        public Pais? Pais { get; set; }        
        public Atleta() { }
    }
}
