using Domain.Entities; 
using Persistence.FiltersDTO;
using Persistence.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Interfaces
{
    public interface IEvaluvatedPromptRepository:IBaseRepositroy<EvaluvatedPrompt>
    {



        public Task<IEnumerable<EvaluvatedPrompt>> PreviousChallenge(string Id,EvaluvatedPromptQuery evaluvatedPromptQuery);

    }
}
