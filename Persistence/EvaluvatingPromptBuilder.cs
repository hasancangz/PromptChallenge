using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence
{
    public class EvaluvatingPromptBuilder
    {

        private readonly EvaluatedPrompt evaluatedPrompt=new EvaluatedPrompt();


        public EvaluvatingPromptBuilder WithScore(double score)
        {

            evaluatedPrompt.Score = score;
            return this;
        }
        public EvaluvatingPromptBuilder WithUserId(string Id)
        {

            evaluatedPrompt.UserID = Id;
            return this;
        }
        public EvaluvatingPromptBuilder WithStartedTime(DateTime startedtime)
        {

            evaluatedPrompt.StartedTime = startedtime;
            return this;
        }
        public EvaluvatingPromptBuilder WithFinishedTime(DateTime finishtime)
        {

            evaluatedPrompt.FinishedTime = finishtime;
            return this;
        }
        public EvaluvatingPromptBuilder WithChallengeCategory(ChallengeCategory challengeCategory)
        {

            evaluatedPrompt.ChallengeCategory = challengeCategory;
            return this;
        }
        public EvaluvatingPromptBuilder WithChallengeLevel(ChallengeLevel challengeLevel)
        {

            evaluatedPrompt.ChallengeLevel = challengeLevel;
            return this;
        }

        public EvaluatedPrompt Build()
        {

            return evaluatedPrompt;
        }

    }
}
