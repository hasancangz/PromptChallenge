using Domain.Entities;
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
    public record OrmDetails : BaseDetails
    {
        public OrmDetails(UserRepository userManager) : base(userManager)
        {
        }


        //template 
        protected override void AssignTechnology(IEnumerable values)
        {
            OrmQuery ormQuery = values.Cast<OrmQuery>().ElementAt(0);

            ChallengeTechnology = ormQuery.OrmTech.ToString();



        }
    }
}
