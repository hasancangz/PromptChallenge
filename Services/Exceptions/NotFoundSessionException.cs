using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public class NotFoundSessionException : ClientException
    {
        public NotFoundSessionException(string? message) : base("Current Session was not found")
        {
        }

        public override HttpStatusCode HttpStatusCode => HttpStatusCode.Unauthorized;
    }
}
