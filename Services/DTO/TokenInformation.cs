using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record TokenInformation
    {


        public virtual string? Issuer { get; init; }

        public virtual string? Audience { get; init; }

        public virtual TimeSpan Expiration { get; init; }

        public virtual string? Key { get; init; }



    }
}
