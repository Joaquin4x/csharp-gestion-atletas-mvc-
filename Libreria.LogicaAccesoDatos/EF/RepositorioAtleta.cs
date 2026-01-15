using Microsoft.EntityFrameworkCore;
using Obligatorio.LogicaAccesoDatos.Excepciones;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.InterfacesRepositorios;

namespace Obligatorio.LogicaAccesoDatos.EF
{
    public class RepositorioAtleta : IRepositorioAtleta
    {
        private ObligatorioContext _context;
        public RepositorioAtleta(ObligatorioContext context)
        {
            _context = context;
        }
        public void Add(Atleta obj)
        {

            throw new NotImplementedException();


            //if (obj == null)
            //    throw new ObjAtletaNullException();
            //_context.Add(obj);
            //_context.SaveChanges();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Atleta> GetAll()
        {
            throw new NotImplementedException();

            //return _context.atletas;
            //    //.Include(atleta => atleta.Pais)
            //    //.OrderBy(atleta => atleta.NombreAtleta.Value)
            //    //.ToList();
        }

        public Atleta GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void UpDate(int id, Atleta obj)
        {
            throw new NotImplementedException();
        }
    }
}
