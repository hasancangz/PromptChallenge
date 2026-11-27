using AutoMapper;
using Domain.Entities;
using Persistence.Repository;
using Services.DTO;
using Services.Exceptions;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CustomServices
{
    public class UserInformationService:IUserInformation
    {
        private readonly UserRepository userRepository1;
        private readonly IMapper mapper1;
        public UserInformationService(UserRepository userRepository,IMapper mapper)
        {
            
            this.userRepository1 = userRepository;
            this.mapper1 = mapper;
        }



        public async Task<IEnumerable<UserProfileDTO>> GetProfile(string Id)
        {

            var profile = await userRepository1.GetUserProfile(Id);

            if (profile == null || profile.Count() == 0)
                throw new NotFoundUser();

            var mappingtodto=mapper1.Map<IEnumerable<UserProfileDTO>>(profile);


            if (mappingtodto == null)
                throw new Exception();

            return mappingtodto;


        }

    }
}
