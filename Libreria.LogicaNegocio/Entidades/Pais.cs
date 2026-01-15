using Obligatorio.LogicaNegocio.V.O.Generic;
using Obligatorio.LogicaNegocio.V.O.Pais;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaNegocio.Entidades
{
    public class Pais
    {
        public int id {  get; set; }
        public NombrePais? NombrePais { get; set; }
        public Delegado? Delegado { get; set; }
    }
}
