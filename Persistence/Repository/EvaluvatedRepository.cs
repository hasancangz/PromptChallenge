using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.FiltersDTO;
using Persistence.Interfaces;
using Persistence.QueryExtentions.EvaluvatedPromptExtension;
using Persistence.QueryExtentions.GeneralExtension;
using System.Linq.Dynamic.Core;


namespace Persistence.Repository
{
    public class EvaluvatedRepository:BaseRepository<EvaluvatedPrompt>, IEvaluvatedPromptRepository
    {


        public EvaluvatedRepository(DbContextPR dbContext):base(dbContext) { }

    

        public async Task<IEnumerable<EvaluvatedPrompt>> PreviousChallenge(string Id,EvaluvatedPromptQuery evaluvatedPromptQuery)
        {

            return await GetQuery().Where(x=>x.UserID==Id).CustomOrderBy<EvaluvatedPrompt>(evaluvatedPromptQuery.SortBy, evaluvatedPromptQuery.isdesc).FilterByDate(evaluvatedPromptQuery.StartedAt, evaluvatedPromptQuery.FinishedAt).Searching(evaluvatedPromptQuery.challengeCategory).Skip((evaluvatedPromptQuery.CurrentPage - 1) * evaluvatedPromptQuery.PageSize).Take(evaluvatedPromptQuery.PageSize).ToListAsync();
        }


        //score yapılabilir

    }
}
