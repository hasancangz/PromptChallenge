using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.FiltersDTO;
using Persistence.Interfaces;
using Persistence.QueryExtentions.evaluatedPromptExtension;
using Persistence.QueryExtentions.GeneralExtension;
using System.Linq.Dynamic.Core;


namespace Persistence.Repository
{
    public class evaluatedRepository:BaseRepository<EvaluatedPrompt>, IevaluatedPromptRepository
    {


        public evaluatedRepository(DbContextPR dbContext):base(dbContext) { }

    

        public async Task<IEnumerable<EvaluatedPrompt>> PreviousChallenge(string Id,evaluatedPromptQuery evaluatedPromptQuery)
        {

            return await GetQuery().Where(x=>x.UserID==Id).CustomOrderBy<EvaluatedPrompt>(evaluatedPromptQuery.SortBy, evaluatedPromptQuery.isdesc).FilterByDate(evaluatedPromptQuery.StartedAt, evaluatedPromptQuery.FinishedAt).Searching(evaluatedPromptQuery.challengeCategory).Skip((evaluatedPromptQuery.CurrentPage - 1) * evaluatedPromptQuery.PageSize).Take(evaluatedPromptQuery.PageSize).ToListAsync();
        }


        //score yapılabilir

    }
}
