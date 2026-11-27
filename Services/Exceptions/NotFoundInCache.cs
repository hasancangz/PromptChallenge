using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    public class NotFoundInCache : ClientException
    {
        public NotFoundInCache(string? message) : base(message)
        {
        }


    }
}
