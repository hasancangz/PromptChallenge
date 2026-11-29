using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record EmailAndToken
    {

        public string Email { get; init; }
        public string Token { get; init; }
    }
}
