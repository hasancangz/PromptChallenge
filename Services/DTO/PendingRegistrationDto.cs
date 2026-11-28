using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record PendingRegistrationDto
    {

        public string Username { get; init; }
        public string Password { get; init; }
        public string Email { get; init; }
    }
}
