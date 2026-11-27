using System;
using System.Collections.Generic;
using System.Text;

namespace Services.AI.ResponseModels
{
    public record EvaluvatingIssue
    {

        public string Id { get; init; }
        public string Status { get; init; }
        public string EarnedWeight { get; init; }
        public string FeedBack { get; init; }

    }
}
