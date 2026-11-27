using Domain.Enums;
using Persistence.QueryDTO;
using Persistence.Repository;
using Services.Factory;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Services.Factory.GameDetails
{
    public record ProgramingDetails : BaseDetails
    {
        public ProgramingDetails(UserRepository userManager) : base(userManager)
        {
        }

        protected override void AssignTechnology(IEnumerable values)
        {

            ProgramingQuery programingQuery = values.Cast<ProgramingQuery>().ElementAt(0);

            ChallengeTechnology=programingQuery.ProgrammingLanguage.ToString();

            Console.WriteLine();

        }
    }
}
