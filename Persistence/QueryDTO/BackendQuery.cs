using Domain.TechnologiesEnums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.QueryDTO
{
    public record BackendQuery
    {


        public BackendFramework  BackendFramework { get; init; }
    }
}
