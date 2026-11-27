using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Dynamic.Core;
using Domain.Entities;
using Domain.Enums;
using System.ComponentModel;

namespace Persistence.QueryExtentions.EvaluvatedPromptExtension
{
    public static class EvaluvatedPromptExtension
    {

        public static IQueryable<EvaluvatedPrompt> Searching(this IQueryable<EvaluvatedPrompt> IQuery,ChallengeCategory? nameofchallenge)
        { 

            if (nameofchallenge is null)
                return IQuery;




            return IQuery.Where(x=>x.ChallengeCategory==nameofchallenge);
              
        }

        public static IQueryable<EvaluvatedPrompt> FilterByDate(this IQueryable<EvaluvatedPrompt> query,DateTime? startedAt,DateTime? finishedAt)
        {

            if (startedAt.HasValue && !finishedAt.HasValue)
                return query.Where(x => x.StartedTime > startedAt.Value);


            if (!startedAt.HasValue && finishedAt.HasValue)
                return query.Where(x => x.FinishedTime<finishedAt.Value);


            if (startedAt.HasValue && finishedAt.HasValue)
                return query.Where(x => x.StartedTime > startedAt.Value && x.FinishedTime<finishedAt.Value);




            return query;

        }

    }
}
