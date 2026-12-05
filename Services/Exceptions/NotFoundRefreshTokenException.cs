using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public class NotFoundRefreshTokenException : ClientException
    {
        public NotFoundRefreshTokenException() : base("Your session has expired")
        {
        }

        public override HttpStatusCode HttpStatusCode => HttpStatusCode.Unauthorized;
    

    }
}
