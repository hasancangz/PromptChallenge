using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Persistence.Repository;
using Services.Factory.GameDetails;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Factory
{
    public static class BasicFactoryForDetails
    {



        public static BaseDetails Create(ChallengeCategory challengeCategory,UserRepository userManager)
        {



            return challengeCategory switch
            {

                ChallengeCategory.Backend => new BackendDetails(userManager),
                ChallengeCategory.SQL => new SqlDetails(userManager),
                ChallengeCategory.ProgrammingLanguage => new ProgramingDetails(userManager),
                ChallengeCategory.ORM => new OrmDetails(userManager)
            };

        }
       
    }
}
