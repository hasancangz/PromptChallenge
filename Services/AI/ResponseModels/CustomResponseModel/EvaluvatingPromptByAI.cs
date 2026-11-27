using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Services.AI.ResponseModels
{

    public record EvaluvatingPromptByAI
    {

        private double RawScore { get; init; }

        public double CurrentScore { get;init; }

        public EvaluvatingIssue[] Results { get; init; }


        [JsonConstructor]
        public EvaluvatingPromptByAI(ChallengeLevel challengeLevel,double rawscore, EvaluvatingIssue[] evaluvatingIssues)
        {

            this.RawScore = rawscore;
            this.Results=evaluvatingIssues;
            CurrentScore = SetCoefficientByLevel(challengeLevel);

        }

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
