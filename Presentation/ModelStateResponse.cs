using System;
using System.Collections.Generic;
using System.Text;

namespace Presentaion
{
    public record ModelStateResponse
    {

        public string? Related { get; init; }
        public string? Message { get; init; }

    }
}
