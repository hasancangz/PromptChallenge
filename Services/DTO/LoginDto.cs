using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record LoginDto
    {

        public string Username { get; set; }
        public string Password { get; set; }

    }
}
