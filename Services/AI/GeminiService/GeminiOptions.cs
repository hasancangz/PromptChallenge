using System;
using System.Collections.Generic;
using System.Text;

namespace Services.AI.GeminiService
{
    public sealed record GeminiOptions
    {

        public string ApiKey { get; init; }
        public string Url { get; init; }
    }
}
