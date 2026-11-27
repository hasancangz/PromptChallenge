using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Exceptions
{
    public class NotFoundUser : ClientException
    {
        public NotFoundUser() : base("User was not found")
        {
        }
    }
}
