using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    internal class EmailNotConfirm : ClientException
    {
        public EmailNotConfirm() : base("Email could'nt be confirmed !! ")
        {
        }

        public override HttpStatusCode HttpStatusCode => HttpStatusCode.RequestTimeout;
    }
}
