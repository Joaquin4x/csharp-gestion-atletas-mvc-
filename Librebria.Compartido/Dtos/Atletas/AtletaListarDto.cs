using Obligatorio.LogicaNegocio.Entidades;

namespace Obligatorio.Compartido.Dtos.Atletas
{
    public record AtletaListarDto (
        int Id,
        string Pais,
        string NombreAtleta
     )
    {
    }
}
