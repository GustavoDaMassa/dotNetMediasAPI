using System;

namespace MediasAPI.Exceptions
{
    public class StandardError
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public int StatusCode { get; set; }
        public string Error { get; set; }
        public string Path { get; set; }

        public StandardError(int statusCode, string error, string path)
        {
            StatusCode = statusCode;
            Error = error;
            Path = path;
        }
    }
}
