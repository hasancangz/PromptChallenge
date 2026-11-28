using FluentValidation;
using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Services.FluentValidation
{
    public class PendingRegistrationValidation:AbstractValidator<PendingRegistrationDto>
    {

        public PendingRegistrationValidation()
        {
            //For Username
            RuleFor(x => x.Username).Matches("[A-ZÇĞİÖŞÜ]").WithMessage("Username must contains at least one uppercase letter!");

            RuleFor(x => x.Username).MinimumLength(8).WithMessage("Username's length should be 8 at least!");

            RuleFor(x => x.Username).MaximumLength(30).WithMessage("Username's length must be less than 30 characters!");

            RuleFor(x => x.Username).NotEmpty().WithMessage("Username must not be empty!");

            RuleFor(x => x.Username).Matches("[0-9]").WithMessage("Username must contains at least one digit ! ");

            //For Password



            RuleFor(x => x.Password).Matches("[0-9]").WithMessage("Password must contains at least one digit ! ");


            RuleFor(x => x.Password).MinimumLength(8).WithMessage("Password's length should be 8 at least!");

            RuleFor(x => x.Username).MaximumLength(15).WithMessage("Password's length must be less than 15 characters!");


            RuleFor(x => x.Password).Matches("[^a-zA-Z0-9]").WithMessage("Password must contains at least one special character");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Password must not be empty!");

            RuleFor(x => x.Password).Matches("[A-ZÇĞİÖŞÜ]").WithMessage("Password must contains at least one uppercase letter!");

            //For Email

            RuleFor(x => x.Email).NotEmpty().WithMessage("Email must not be empty").EmailAddress().WithMessage("EmailAdress should fit the standard format of email");

            RuleFor(x => x.Email).MaximumLength(256).WithMessage("Length of EmailAdress must be less than 256 characters");





        }

    }
}
