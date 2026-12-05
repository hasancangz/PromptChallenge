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


            CreateMap<EvaluvatedPrompt, EvaluvatedPromptDto>();

            CreateMap<UserProfile, DtoForLeaderBoard>();

            CreateMap<UserProfile, UserProfileDTO>();

            CreateMap<PendingRegistration, UserTemplate>();

        }
    }
}
