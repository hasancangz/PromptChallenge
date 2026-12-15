using AutoMapper;
using Domain.Dto;
using Domain.Entities;
using Services.DTO;

namespace PromptChallenge
{
    public class MappingProfile:Profile
    {

       

        public MappingProfile()
        {


            CreateMap<EvaluatedPrompt, evaluatedPromptDto>();

            CreateMap<UserProfile, DtoForLeaderBoard>();

            CreateMap<UserProfile, UserProfileDTO>();

        }
    }
}
