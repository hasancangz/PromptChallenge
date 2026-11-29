using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record EmailDto
    {

        public string FromName { get; init; }
        public string Host { get; init; }
        public int Port { get; init; }
        public string FromEmail { get; init; }

        public string Password { get; set; }
    }
}
