using Domain.Dto;
using Persistence;
using Persistence.FiltersDTO;
using Persistence.Repository;
using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IGameHistory
    {

        public  Task<PagedList< DtoForLeaderBoard>> LeaderBoard(BaseQuery baseQuery);

        public Task<PagedList<EvaluvatedPromptDto>> PreviousEvaluvatedPrompt(string Id,EvaluvatedPromptQuery evaluvatedPromptQuery);
    }
}
