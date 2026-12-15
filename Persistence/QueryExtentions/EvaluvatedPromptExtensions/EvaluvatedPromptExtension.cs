using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Dynamic.Core;
using Domain.Entities;
using Domain.Enums;
using System.ComponentModel;

namespace Persistence.QueryExtentions.evaluatedPromptExtension
{
    public static class evaluatedPromptExtension
    {

        public static IQueryable<EvaluatedPrompt> Searching(this IQueryable<EvaluatedPrompt> IQuery,ChallengeCategory? nameofchallenge)
        { 

            if (nameofchallenge is null)
                return IQuery;




            return IQuery.Where(x=>x.ChallengeCategory==nameofchallenge);
              
        }

        public static IQueryable<EvaluatedPrompt> FilterByDate(this IQueryable<EvaluatedPrompt> query,DateTime? startedAt,DateTime? finishedAt)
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
