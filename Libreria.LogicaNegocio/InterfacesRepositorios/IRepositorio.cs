using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorio <T>
    {
        void Add(T obj);
        void Delete (int id);  
        void UpDate (int id, T obj);
        T GetById(int id);
        IEnumerable<T> GetAll();

    }
}
