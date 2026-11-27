using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Persistence.QueryDTO;
using Persistence.Repository;
using Services.Factory;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Services.Factory.GameDetails
{
    public abstract  record  BaseDetails : IDetails
    {

        protected UserRepository userManager1;

        protected BaseDetails(UserRepository userManager)
        {

            this.userManager1 = userManager;
        }
     

        public string ChallengeLevel { get; private set; }
        public string ChallengeCategory { get; private set; }

        public string ChallengeTechnology { get;  protected set; }


  


        internal async Task Initilaze(string Id,ChallengeCategory challengeCategory,ChallengeLevel challengeLevel)
        {

            this.ChallengeLevel = challengeLevel.ToString();
            this.ChallengeCategory = challengeCategory.ToString();


             var techRecord= await userManager1.Technology(Id, challengeCategory);

            AssignTechnology(techRecord);

        }

    
        protected abstract void AssignTechnology(IEnumerable values);


        
    }
}
