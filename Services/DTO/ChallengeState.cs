using Domain.Enums;
using Services.AI.ResponseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record ChallengeState
    {



        public CreatingQuestionResult Question { get; }
        public DateTime StartedAt { get; }
        public DateTime ExpiredAt { get; }

        public ChallengeLevel  ChallengeLevel { get;}

        public ChallengeCategory  ChallengeCategory { get;}
       
        


        public ChallengeState(DateTime startedat,DateTime expiredtime,ChallengeLevel challengeLevel, CreatingQuestionResult     question, ChallengeCategory challengeCategory)
        {
            this.ChallengeCategory=challengeCategory;
            this.StartedAt = startedat;
            this.ExpiredAt = expiredtime;
            this.Question=question;
            this.ChallengeLevel=challengeLevel;

        }
    }
}
