using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public class UserNameAlreadyTakenException : ClientException
    {
        public UserNameAlreadyTakenException(string? value) : base($"{value} username has already taken")
        {
        }

        public override HttpStatusCode HttpStatusCode => HttpStatusCode.Conflict;
    }
}
