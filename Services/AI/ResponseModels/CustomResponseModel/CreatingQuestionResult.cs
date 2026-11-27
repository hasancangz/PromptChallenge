using Mscc.GenerativeAI.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.AI.ResponseModels
{
    public sealed record CreatingQuestionResult 
    {

        public string Scenario { get; init; }
        public int ErrorCount { get; init; }

        public Group[] Groups { get; init; }

        public Issue[] issues { get; init; }

    }
}
