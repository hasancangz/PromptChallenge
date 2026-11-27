using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Exceptions
{
    public class WrongPassword : ClientException
    {
        public WrongPassword() : base("Wrong Password !! Please try again")
        {
        }
    }
}
