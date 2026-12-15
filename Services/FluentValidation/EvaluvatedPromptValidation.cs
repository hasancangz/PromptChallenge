using Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.FluentValidation
{
    public class evaluatedPromptValidation:AbstractValidator<EvaluatedPrompt>
    {


        public evaluatedPromptValidation()
        {
            

            RuleFor(evaluatedprompt=>evaluatedprompt.Score).GreaterThanOrEqualTo(0);

        }


    }
}
