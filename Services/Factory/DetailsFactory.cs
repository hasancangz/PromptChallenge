using Domain.Enums;
using Persistence.Repository;
using Services.Factory.GameDetails;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Factory
{
    public static class DetailsFactory
    {

        public static async Task<IDetails> CreateDetails(string Id,ChallengeCategory challengeCategory,ChallengeLevel challengeLevel,UserRepository userRepository)
        {


            BaseDetails details = BasicFactoryForDetails.Create(challengeCategory,userRepository);

            await details.Initilaze(Id, challengeCategory, challengeLevel);

            return details;
        }

    }
}
