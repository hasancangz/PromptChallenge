using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.FiltersDTO
{
    public record  EvaluvatedPromptQuery:BaseQuery
    {

       private DateTime startedat;
       private DateTime finisheddat;

        public DateTime StartedAt { get; init; } = DateTime.MinValue;
        public DateTime FinishedAt { get; init; } = DateTime.MaxValue;
        
        public string? SortBy  { get; init; }
        public ChallengeCategory? challengeCategory { get; init; }

        public bool? isdesc { get; init; }





    }
}
