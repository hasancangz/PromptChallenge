using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Persistence.Interfaces;
using Persistence.Repository;
using Services.DTO;
using Services.Exceptions;
using Services.Helpers;
using Services.Interfaces;
using Services.Interfaces.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Services.CustomServices
{
    public class RegisterService:IRegisterService
    {
        private readonly UserManager<UserProfile> userManager;
        private readonly IPendingRegistrationRepository pendingRegistrationRepository1;

        private readonly IEmailService emailService1;

        private readonly UserRepository userRepository;

        private readonly IOptions<UrlInfo> UrlInfo;




        public RegisterService(UserManager<UserProfile> userManager,IPendingRegistrationRepository pendingRegistrationRepository,IEmailService emailService,UserRepository userRepository,IOptions<UrlInfo> urlinfo)
        { 
            this.userManager = userManager;
            this.pendingRegistrationRepository1 = pendingRegistrationRepository;
            this.UrlInfo = urlinfo;
            this.emailService1 = emailService;
            this.userRepository = userRepository;
        }

        


        public async Task RegisterProcess(PendingRegistrationDto registerDto)
        {


            var verificationTokenDto = await CreatePendingRegitration(registerDto);

            var email =SendEmailForConfirm.SendTokenToUser(verificationTokenDto, emailService1, UrlInfo);
        }
    
        private async Task<VerificationTokenDto> CreatePendingRegitration(PendingRegistrationDto registerDto)
        {

            //bool yapılabilir
            var username = await userRepository.CheckUserName(registerDto.Username);

            if (username)
                throw new UserNameAlreadyTakenException(registerDto.Username);

            var email = await userRepository.CheckEmail(registerDto.Email);

            if (email)
                throw new EmailAlreadyTakenException(registerDto.Email);


            var Pendingusername = await pendingRegistrationRepository1.CheckUserName(registerDto.Username);

            if (Pendingusername)
                throw new UserNameToBeReceived(registerDto.Username);

            var Pendingemail=await pendingRegistrationRepository1.CheckEmail(registerDto.Email);

            if (Pendingemail)
            {
                await pendingRegistrationRepository1.DeleteToken(registerDto.Email);
            }



            var token = GenerateEmailToken.CreateEmailToken();

            var pendingregistration = new PendingRegistration()
            {

                Email = registerDto.Email,
                ExpiredTime = DateTime.UtcNow.AddMinutes(30),
                Username = registerDto.Username,
                PasswordHash = userManager.PasswordHasher.HashPassword(new UserProfile(), registerDto.Password),
                Token = GenerateEmailToken.Hashing(token)


            };
            await pendingRegistrationRepository1.Add(pendingregistration);
            await pendingRegistrationRepository1.SaveChanges();


            return new VerificationTokenDto()
            {

                Token = token,
                Email = registerDto.Email
            };

        }

        public async Task AddVerifiedUser(UserTemplate userTemplate)
        {


            var user = new UserProfile()
            {

                Email = userTemplate.Email,
                PasswordHash = userTemplate.PasswordHash,
                UserName = userTemplate.Username,
                EmailConfirmed = true,
                PhoneNumberConfirmed = false,
                AccessFailedCount = 0,
                LockoutEnabled = false,
                TwoFactorEnabled = false,
            };


           var identityresult=await userManager.CreateAsync(user);

            if (!identityresult.Succeeded)
                throw new UserNotCreated();
        }


    }
}
