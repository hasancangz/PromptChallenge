using System;
using System.Collections.Generic;
using System.Text;

namespace Services.AI.RequestModels
{
    internal sealed record GeminiContent
    {

        public GeminiPart[] Parts { get; init; }

           
    }
}
