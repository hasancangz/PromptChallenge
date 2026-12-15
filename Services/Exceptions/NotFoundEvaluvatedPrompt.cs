using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Exceptions
{
    public class NotFoundevaluatedPrompt : ClientException
    {
        public NotFoundevaluatedPrompt(string? message) : base(message)
        {
        }


    }
}
