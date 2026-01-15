namespace Obligatorio.LogicaNegocio.V.O.Usuario
{
    public record Email
    {

        public Email(string value)
        {
            this.Value = value;
        }

        public string Value { get; set; }
    }
}