using System;

namespace MediasAPI.Exceptions
{
    public class DataIntegrityException : Exception
    {
        public DataIntegrityException() { }

        public DataIntegrityException(string attribute)
            : base($"The attribute {attribute} already exists for this context") { }

        public DataIntegrityException(string message, Exception inner)
            : base(message, inner) { }
    }
}
