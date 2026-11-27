using FluentValidation;
using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.FluentValidation
{
    public class ChallengeResponseValidator:AbstractValidator<ChallengeResponse>
    {
        public ChallengeResponseValidator()
        {
            RuleFor(x => x.ClientResponse).MaximumLength(2500).WithMessage("The prompt of response must not be consist of 2500 char").NotEmpty().WithMessage("The prompt of response must not be empty");



        }
    }
}
