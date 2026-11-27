using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Exceptions
{
    public class NotFoundEvaluvatedPrompt : ClientException
    {
        public NotFoundEvaluvatedPrompt(string? message) : base(message)
        {
        }


    }
}
