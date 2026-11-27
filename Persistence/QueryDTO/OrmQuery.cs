using Domain.TechnologiesEnums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.QueryDTO
{
    public record OrmQuery
    {
        public ORMTechnologies OrmTech { get; init; }
    }
}
