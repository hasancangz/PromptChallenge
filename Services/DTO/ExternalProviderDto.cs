using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record ExternalProviderDto
    {

        public string? ProviderName { get; init; }
        public string? ProviderKey { get; init; }

        public string? ProviderEmail { get; init; }
        public bool? EmailVerified { get; init; }


    }
}
