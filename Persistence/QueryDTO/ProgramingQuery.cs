using Domain.TechnologiesEnums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.QueryDTO
{
    public  record  ProgramingQuery
    {


        public ProgrammingLanguages ProgrammingLanguage { get; init; }
    }
}
