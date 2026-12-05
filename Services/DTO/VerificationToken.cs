using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record VerificationTokenDto
    {

        public string Token { get; init; }
        public string Email { get; init; }
    }
}
