using Persistence.QueryDTO;
using Persistence.Repository;
using Services.Factory;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Services.Factory.GameDetails
{
    public record BackendDetails :BaseDetails
    {
        public BackendDetails(UserRepository userManager) : base(userManager)
        {
        }

        protected override void AssignTechnology(IEnumerable values)
        {

            BackendQuery backendQuery = values.Cast<BackendQuery>().ElementAt(0);

            ChallengeTechnology = backendQuery.BackendFramework.ToString();

        }

    }
}
