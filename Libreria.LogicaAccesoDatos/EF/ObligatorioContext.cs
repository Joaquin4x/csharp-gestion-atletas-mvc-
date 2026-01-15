using Microsoft.EntityFrameworkCore;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaAccesoDatos.EF.Config;
namespace Obligatorio.LogicaAccesoDatos.EF
{
    public class ObligatorioContext : DbContext
    {
        public DbSet<Usuario> usuarios { get; set; }
        //public DbSet<Atleta> atletas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"
                        Data Source = (localdb)\MSSQLLocalDB; 
                        Initial Catalog = obligatorio; 
                        Integrated Security = True;"
            );
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        }

    }
}
