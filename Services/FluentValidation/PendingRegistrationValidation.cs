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


            RuleFor(x => x.Username)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Username must not be empty!")
                .MinimumLength(3).WithMessage("Username must be at least 3 characters!")
                .MaximumLength(30).WithMessage("Username must be at most 30 characters!")
                .Matches(@"^[a-zA-Z0-9çğıöşüÇĞİÖŞÜ._-]+$")
                .WithMessage("Username can only contain letters, digits, '.', '_' and '-'");


            //For Password



            RuleFor(x => x.Password).Cascade(CascadeMode.Stop).Matches("[0-9]").WithMessage("Password must contains at least one digit ! ").MinimumLength(8).WithMessage("Password's length should be 8 at least!").MaximumLength(20).WithMessage("Password's length must be less than 20 characters!").Matches("[^a-zA-Z0-9]").WithMessage("Password must contains at least one special character").NotEmpty().WithMessage("Password must not be empty!").Matches("[A-ZÇĞİÖŞÜ]").WithMessage("Password must contains at least one uppercase letter!");








            //For Email

            RuleFor(x => x.Email).NotEmpty().WithMessage("Email must not be empty").EmailAddress().WithMessage("EmailAdress should fit the standard format of email");

            RuleFor(x => x.Email).MaximumLength(256).WithMessage("Length of EmailAdress must be less than 256 characters");





        }

    }
}
