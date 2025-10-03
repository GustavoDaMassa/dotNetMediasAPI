using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediasAPI.Exceptions
{
    public class NoSuchElementException : Exception
    {
        public NoSuchElementException(string message) : base(message) { }
    }
}