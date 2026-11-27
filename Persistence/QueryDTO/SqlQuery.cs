using Domain.Entities;
using Domain.TechnologiesEnums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.QueryDTO
{
    public record SqlQuery
    {

        public SqlTechnologies SqlTech { get; init; }

    }
}
