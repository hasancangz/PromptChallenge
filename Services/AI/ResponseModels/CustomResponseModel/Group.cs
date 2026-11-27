using System;
using System.Collections.Generic;
using System.Text;

namespace Services.AI.ResponseModels
{
    public record Group
    {


        public string GroupName { get; init; }

        public CodeBlock[] items { get; init; }


    }
}
