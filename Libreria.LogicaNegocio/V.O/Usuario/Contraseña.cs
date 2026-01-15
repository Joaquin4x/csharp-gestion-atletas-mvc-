namespace Obligatorio.LogicaNegocio.V.O.Usuario
{
    public record Contraseña
    {
        public string Value { get; set; }

        public Contraseña(string value)
        {
            Value = value;
        }
    }
}