using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public class UserNotCreated : AppException
    {
        public UserNotCreated() : base("User could'nt be created")
        {
        }

        public override LogLevel LogLevel =>LogLevel.Error;

        public override HttpStatusCode HttpStatusCode =>HttpStatusCode.InternalServerError;
    }
}
