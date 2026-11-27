using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record LoginDto
    {

        public string Username { get; init; }
        public string Password { get; init; }

    }
}
