using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public abstract class ServerException : AppException
    {
        protected ServerException(string? message) : base(message)
        {
        }

        public override LogLevel LogLevel => LogLevel.Error;

        public override HttpStatusCode HttpStatusCode => HttpStatusCode.InternalServerError;
    }
}
