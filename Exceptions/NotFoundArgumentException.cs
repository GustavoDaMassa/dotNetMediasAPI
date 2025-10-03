using System;

namespace MediasAPI.Exceptions
{
    public class NotFoundArgumentException : Exception
    {
        public NotFoundArgumentException() { }

        public NotFoundArgumentException(string message)
            : base(message) { }

        public NotFoundArgumentException(string message, Exception inner)
            : base(message, inner) { }
    }
}
