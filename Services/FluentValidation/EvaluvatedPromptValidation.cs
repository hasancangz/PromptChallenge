using Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.FluentValidation
{
    public class EvaluvatedPromptValidation:AbstractValidator<EvaluvatedPrompt>
    {


        public EvaluvatedPromptValidation()
        {
            

            RuleFor(evaluvatedprompt=>evaluvatedprompt.Score).GreaterThanOrEqualTo(0);

        }


    }
}
