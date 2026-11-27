//using FluentValidation;
//using Persistence.QueryDTO;
//namespace Services.FluentValidation
//{
//    public class GameDetailsValidation : AbstractValidator<GameDetails>
//    {


//        public GameDetailsValidation()
//        {


//            RuleFor(gamedetails => gamedetails.ChallengeLevel).NotNull().WithMessage("Please choose a level");
//            RuleFor(gamedetails => gamedetails.ChallengeCategory).NotNull().WithMessage("Please choose a challenge category");
//        }

//    }
//}
