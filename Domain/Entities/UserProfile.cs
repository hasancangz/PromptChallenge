using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
    public class UserProfile:IdentityUser
    {



        public ChosenTechnologs ChosenTechnologies { get; set; } = new();
        public IEnumerable<EvaluatedPrompt>? EvaluatedPrompts { get; set; }


        public IEnumerable<RefreshTokenSession>? RefreshTokenSessions { get; set; }



    }
}
