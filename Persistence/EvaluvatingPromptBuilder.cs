using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence
{
    public class EvaluvatingPromptBuilder
    {

        private readonly EvaluvatedPrompt evaluvatedPrompt=new EvaluvatedPrompt();


        public EvaluvatingPromptBuilder WithScore(double score)
        {

            evaluvatedPrompt.Score = score;
            return this;
        }
        public EvaluvatingPromptBuilder WithUserId(string Id)
        {

            evaluvatedPrompt.UserID = Id;
            return this;
        }
        public EvaluvatingPromptBuilder WithStartedTime(DateTime startedtime)
        {

            evaluvatedPrompt.StartedTime = startedtime;
            return this;
        }
        public EvaluvatingPromptBuilder WithFinishedTime(DateTime finishtime)
        {

            evaluvatedPrompt.FinishedTime = finishtime;
            return this;
        }
        public EvaluvatingPromptBuilder WithChallengeCategory(ChallengeCategory challengeCategory)
        {

            evaluvatedPrompt.ChallengeCategory = challengeCategory;
            return this;
        }
        public EvaluvatingPromptBuilder WithChallengeLevel(ChallengeLevel challengeLevel)
        {

            evaluvatedPrompt.ChallengeLevel = challengeLevel;
            return this;
        }

        public EvaluvatedPrompt Build()
        {

            return evaluvatedPrompt;
        }

    }
}
