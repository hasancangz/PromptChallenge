using Domain.Entities; 
using Persistence.FiltersDTO;
using Persistence.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Interfaces
{
    public interface IevaluatedPromptRepository:IBaseRepositroy<EvaluatedPrompt>
    {



        public Task<IEnumerable<EvaluatedPrompt>> PreviousChallenge(string Id,evaluatedPromptQuery evaluatedPromptQuery);

    }
}
