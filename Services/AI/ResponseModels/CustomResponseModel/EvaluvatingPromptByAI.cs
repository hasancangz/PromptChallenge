using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Services.AI.ResponseModels
{

    public record EvaluvatingPromptByAI
    {

        public double RawScore { get; init; }

        public string overallFeedback { get;init; }

        public EvaluvatingIssue[] Results { get; init; }


        [JsonIgnore]
        public double CurrentScore { get; init; }


        public EvaluvatingPromptByAI WithLevel(ChallengeLevel challengeLevel)
        {

            return this with { CurrentScore = SetCoefficientByLevel(challengeLevel) };
        }

        private double SetCoefficientByLevel(ChallengeLevel challengeLevel)
        {

            return challengeLevel switch
            {

                ChallengeLevel.Easy => RawScore * 1.0,
                ChallengeLevel.Medium => RawScore * 1.5,
                ChallengeLevel.Hard => RawScore * 2.0

            };

        }



    }
}
