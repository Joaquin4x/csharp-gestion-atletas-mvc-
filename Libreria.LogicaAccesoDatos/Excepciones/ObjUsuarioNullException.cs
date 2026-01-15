using System.Runtime.Serialization;

namespace Obligatorio.LogicaAccesoDatos.Excepciones
{
    [Serializable]
    public class ObjUsuarioNullException : Exception
    {
        public ObjUsuarioNullException()
        {
        }

        public ObjUsuarioNullException(string? message) : base(message)
        {
        }

        public ObjUsuarioNullException(string? message, Exception? innerException) : base(message, innerException)
        {
        }

        protected ObjUsuarioNullException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}