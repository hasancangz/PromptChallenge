using Domain.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Services.Factory
{
    public interface IDetails
    {

  
        public string ChallengeCategory { get; }
        public string ChallengeLevel { get; }
        public string ChallengeTechnology { get; }


    }
}
