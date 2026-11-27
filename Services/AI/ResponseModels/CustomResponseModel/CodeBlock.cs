using System;
using System.Collections.Generic;
using System.Text;

namespace Services.AI.ResponseModels
{
    public record CodeBlock
    {

        public string Name { get; init; }
        public string Code { get; init; }


    }
}
