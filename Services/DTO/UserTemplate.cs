using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record UserTemplate
    {

        public string Username { get; init; }
        public string PasswordHash { get; init; }
        public string Email { get; init; }
    }
}
