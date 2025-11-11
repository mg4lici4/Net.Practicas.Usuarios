namespace Net.Practicas.Usuarios.Domain.Exceptions
{
    public class NombreNotUniqueException : Exception
    {
        public NombreNotUniqueException() : base() { }
        public NombreNotUniqueException(string message) : base(message) { }
        public NombreNotUniqueException(string message, Exception exception) : base(message, exception) { }
    }
}
