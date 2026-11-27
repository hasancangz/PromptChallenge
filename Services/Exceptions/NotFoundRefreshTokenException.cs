using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public class NotFoundRefreshTokenException : ClientException
    {
        public NotFoundRefreshTokenException() : base("Any Active Refresh Token was not found")
        {
        }

        public override HttpStatusCode HttpStatusCode => HttpStatusCode.Unauthorized;
    

    }
}
