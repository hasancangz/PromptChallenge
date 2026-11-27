using System;
using System.Collections.Generic;
using System.Text;

namespace Services.AI.ResponseModels
{
    public record Issue
    {

        public string id { get; init; }
        public string Group { get; init; }
        public string Location { get; init; }
        public string Category { get; init; }
        public string Severity { get; init; }
        public int Weight { get; init; }
        public string Criteria { get; init; }



    }
}
