using AutoMapper;
using Domain.Entities;
using Persistence.Interfaces;
using Services.DTO;
using Services.Exceptions;
using Services.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CustomServices
{
    public class VerifyEmailRequest
    {

        private readonly IPendingRegistrationRepository pendingRegistrationRepository;

        private readonly IMapper mapper;    

        public VerifyEmailRequest(IPendingRegistrationRepository pendingRegistrationRepository1,IMapper mapper)
        {

            this.pendingRegistrationRepository = pendingRegistrationRepository1;

            this .mapper = mapper;  
        }

        public async Task<UserTemplate> VerifyToken(VerificationTokenDto verificationTokenDto)
        {


            var HashToken = GenerateEmailToken.Hashing(verificationTokenDto.Token);

            var controltoken = await pendingRegistrationRepository.CheckToken(HashToken,verificationTokenDto.Email);

            if (controltoken == null)
                throw new EmailNotConfirm();


           var usertemplate=mapper.Map<UserTemplate>(controltoken);

             await pendingRegistrationRepository.DeleteToken(HashToken);

            await pendingRegistrationRepository.SaveChanges();

            return usertemplate;
        }



    }
}
