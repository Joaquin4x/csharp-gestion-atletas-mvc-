using Microsoft.EntityFrameworkCore;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.V.O.Usuario;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Reflection.Emit;
namespace Obligatorio.LogicaAccesoDatos.EF.Config
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            // indico a EF que Email es un VO de un solo atributo
            // configura el VO de email en este caso con hasConversion porque luego
            //vamos a crear un indice unico 
            var emailConvert = new ValueConverter<Email, string>(
                v => v.Value,
                    v => new Email(v)
                 );
            builder.Property(a => a.Email).HasConversion(emailConvert);
            builder.HasIndex(a => a.Email).IsUnique();

            var contraseñaConvert = new ValueConverter<Contraseña, string>(
                v => v.Value,
                    v => new Contraseña(v)
                 );
            builder.Property(a => a.Contraseña).HasConversion(contraseñaConvert);
            builder.HasIndex(a => a.Contraseña).IsUnique();

        }
    }
}
