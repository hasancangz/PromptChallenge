using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    public class EvaluvatedPrompt
    {

        public Guid ID { get; set; }
        public DateTime StartedTime{ get; set; }
        public DateTime FinishedTime { get; set; }

        [NotMapped]
        public TimeSpan ElapsedMs =>
            FinishedTime - StartedTime;

        public  ChallengeCategory ChallengeCategory { get; set; }

        public  ChallengeLevel ChallengeLevel { get; set; }
        public  double Score { get; set; }

        public UserProfile UserProfile { get; set; }

        public string UserID { get; set; }


    }
}
