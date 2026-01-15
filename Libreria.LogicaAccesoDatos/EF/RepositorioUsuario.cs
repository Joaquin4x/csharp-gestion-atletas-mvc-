using Obligatorio.LogicaAccesoDatos.Excepciones;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.InterfacesRepositorios;

namespace Obligatorio.LogicaAccesoDatos.EF
{
    public class RepositorioUsuario : IRepositorioUsuario
    {

        private ObligatorioContext _context;
        public RepositorioUsuario(ObligatorioContext context) 
        {
            _context = context;
        }
        public void Add(Usuario obj)
        {
            if(obj == null)
            {
                throw new ObjUsuarioNullException("No se recibió el usuario válido");
            }
            _context.Add(obj);
            _context.SaveChanges();
        }


        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Usuario> GetAll()
        {

            return _context.usuarios.ToList();
        }

        public Usuario GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void UpDate(int id, Usuario obj)
        {
            throw new NotImplementedException();
        }
    }
}
