using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.QueryDTO
{
    public record GameDetails
    {


      public  ChallengeCategory ChallengeCategory { get; init; }

        public ChallengeLevel ChallengeLevel { get; init; }
    }
}
