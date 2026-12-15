using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record evaluatedPromptDto
    {

       

        public TimeSpan ElapsedMs { get; init; }

        public ChallengeCategory ChallengeCategory { get; init; }

        public ChallengeLevel ChallengeLevel { get; init; }
        public double Score { get; init; }

    }
}
