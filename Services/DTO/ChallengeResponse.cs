using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record ChallengeResponse
    {

     
        public string ClientResponse{ get; init; }

        public ChallengeResponse(string ClientResponse)
        {
            this.ClientResponse = ClientResponse;
        }
    }
}
