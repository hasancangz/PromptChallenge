using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record TokenInformation
    {


        public  string? Issuer { get; init; }

        public  string? Audience { get; init; }

        public  TimeSpan Expiration { get; init; }

        public  string? Key { get; init; }



    }
}
