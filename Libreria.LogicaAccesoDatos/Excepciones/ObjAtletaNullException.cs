using System.Runtime.Serialization;

namespace Obligatorio.LogicaAccesoDatos.Excepciones
{
    [Serializable]
    public class ObjAtletaNullException : Exception
    {
        public ObjAtletaNullException()
        {
        }

        public ObjAtletaNullException(string? message) : base(message)
        {
        }

        public ObjAtletaNullException(string? message, Exception? innerException) : base(message, innerException)
        {
        }

        protected ObjAtletaNullException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}