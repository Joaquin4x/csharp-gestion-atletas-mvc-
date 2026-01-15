using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaNegocio.InterfacesCasoUso
{
    public interface IListar <T>
    {
        IEnumerable<T> Ejecutar();
    }
}
