using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Helpers
{
    public static class AssignTime
    {


        public static DateTime CreatingTimeState(ChallengeLevel challengeLevel)
        {
            return (challengeLevel) switch
            {


                ChallengeLevel.Hard => DateTime.UtcNow.AddMinutes(50),
                ChallengeLevel.Medium => DateTime.UtcNow.AddMinutes(30),
                ChallengeLevel.Easy => DateTime.UtcNow.AddMinutes(10)

            };
        }


    }
}
