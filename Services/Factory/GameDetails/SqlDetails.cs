using Persistence.QueryDTO;
using Persistence.Repository;
using Services.Factory;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Services.Factory.GameDetails
{
    public record SqlDetails : BaseDetails
    {
        public SqlDetails(UserRepository userManager) : base(userManager)
        {
        }

        protected override void AssignTechnology(IEnumerable values)
        {

            SqlQuery sqlQuery = values.Cast<SqlQuery>().ElementAt(0);

            ChallengeTechnology = sqlQuery.SqlTech.ToString();

        }
    }
}
