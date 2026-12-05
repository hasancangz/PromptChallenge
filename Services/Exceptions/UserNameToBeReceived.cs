using Services.Exceptions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public class UserNameToBeReceived : ClientException
    {
        public UserNameToBeReceived(string? value) : base($"{value} username is being  taken now")
        {
        }

        public override HttpStatusCode HttpStatusCode => HttpStatusCode.Conflict;


    }
}
