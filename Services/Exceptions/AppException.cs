using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public abstract class AppException : Exception
    {

        public abstract LogLevel LogLevel { get;  }
        public abstract HttpStatusCode HttpStatusCode { get; }

        public AppException(string? message) : base(message)
        {
        }
    }
}
