using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public abstract class ClientException : AppException
    {
        protected ClientException(string? message) : base(message)
        {
        }

        
        public override LogLevel LogLevel => LogLevel.Warning;
        public override HttpStatusCode HttpStatusCode => HttpStatusCode.NotFound;
    }
}
