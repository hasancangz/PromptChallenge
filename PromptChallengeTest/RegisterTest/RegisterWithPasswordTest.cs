using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using Moq;
using Mscc.GenerativeAI.Types;
using Persistence.Interfaces;
using Services.CustomServices;
using Services.DTO;
using Services.Exceptions;
using Services.FluentValidation;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using static Mscc.GenerativeAI.Help;

namespace PromptChallengeTest.RegisterTest
{
    public class RegisterWithPasswordTest
    {



        [Fact]
        public async Task RegisterProcess_RegisterProcessShouldntBegin_WhenUserNameIsTakenByOtherElse()
        {

            var PendingregistrationsRepository = new Mock<IPendingRegistrationRepository>();

            var EmailService = new Mock<IEmailService>();

            var userRepository = new Mock<IUserRepository>();

            var Ipasswordhasher = new Mock<IPasswordHasher<UserProfile>>();

            var IuserStore = new Mock<IUserStore<UserProfile>>();

            var Option = new Mock<IOptions<UrlInfo>>();




            var usermanager = new UserManager<UserProfile>(IuserStore.Object, null, passwordHasher: Ipasswordhasher.Object, null, null, null, null, null, null);


            var pendingregistration = new PendingRegistrationDto()
            {
                Password = "password",
                Username = "username",
                Email = "email@gmail.com"
            };

            userRepository.Setup(x => x.CheckUserName(pendingregistration.Username)).ReturnsAsync(true);




            var registerservice = new RegisterService(usermanager, PendingregistrationsRepository.Object, EmailService.Object, userRepository.Object, Option.Object);


            await Assert.ThrowsAsync<UserNameAlreadyTakenException>(async () =>
            {


                await registerservice.RegisterProcess(pendingregistration);
            });

            PendingregistrationsRepository.VerifyNoOtherCalls();

            EmailService.VerifyNoOtherCalls();

            userRepository.Verify(x => x.CheckEmail(pendingregistration.Email), Times.Never());

            userRepository.Verify(x => x.CheckUserName(pendingregistration.Username), Times.Once());

        }

        [Fact]
        public async Task RegisterProcess_RegisterProcessShouldntBegin_WhenUserNameIsBeingTakenByOtherElseInPendingRegistration()
        {

            var PendingregistrationsRepository = new Mock<IPendingRegistrationRepository>();

            var EmailService = new Mock<IEmailService>();

            var userRepository = new Mock<IUserRepository>();

            var Ipasswordhasher = new Mock<IPasswordHasher<UserProfile>>();

            var IuserStore = new Mock<IUserStore<UserProfile>>();

            var Option = new Mock<IOptions<UrlInfo>>();




            var usermanager = new UserManager<UserProfile>(IuserStore.Object, null, passwordHasher: Ipasswordhasher.Object, null, null, null, null, null, null);


            var pendingregistration = new PendingRegistrationDto()
            {
                Password = "password",
                Username = "username",
                Email = "email@gmail.com"
            };


            PendingregistrationsRepository.Setup(x => x.CheckUserName(pendingregistration.Username)).ReturnsAsync(true);

            userRepository.Setup(x => x.CheckUserName(pendingregistration.Username)).ReturnsAsync(false);

            userRepository.Setup(x => x.CheckEmail(pendingregistration.Email)).ReturnsAsync(false);



            var registerservice = new RegisterService(usermanager, PendingregistrationsRepository.Object, EmailService.Object, userRepository.Object, Option.Object);


            await Assert.ThrowsAsync<UserNameToBeReceived>(async () =>
            {


                await registerservice.RegisterProcess(pendingregistration);
            });


            EmailService.VerifyNoOtherCalls();

            userRepository.Verify(x => x.CheckEmail(pendingregistration.Email), Times.Once());

            userRepository.Verify(x => x.CheckUserName(pendingregistration.Username), Times.Once());

            PendingregistrationsRepository.Verify(x => x.CheckUserName(pendingregistration.Username), Times.Once());

        }

        [Theory]
        [InlineData("12", "Password785.", "test@gmail.com")]
        [InlineData("12131651312065125194161332146513263216121613", "Password785.", "test@gmail.com")]
        [InlineData("123!", "Password785.", "test@gmail.com")]
        public void RegisterProcess_CheckValdationRulesOfUserName_(string username, string password, string email)
        {

            var fluentvalidate = new PendingRegistrationValidation();

            var pendingregistration = new PendingRegistrationDto()
            {
                Password = password,
                Username = username,
                Email = email
            };




            var validate = fluentvalidate.Validate(pendingregistration);

            Assert.False(validate.IsValid);

            Assert.Contains(validate.Errors, x => x.PropertyName == "Username");

        }


        [Fact]
        public async Task RegisterProcess_RegisterProcessrShouldCreatePendingRegistration_WhenAllProcessBecomeTrue()
        {

            //Arrange
            var PendingregistrationsRepository = new Mock<IPendingRegistrationRepository>();

            var EmailService = new Mock<IEmailService>();

            var userRepository = new Mock<IUserRepository>();

            var Ipasswordhasher = new Mock<IPasswordHasher<UserProfile>>();

            var IuserStore = new Mock<IUserStore<UserProfile>>();

            var Option = new Mock<IOptions<UrlInfo>>();

            string Email=null;

           


            var usermanager = new UserManager<UserProfile>(IuserStore.Object, null, passwordHasher: Ipasswordhasher.Object, null, null, null, null, null, null);


            var pendingregistrationdto= new PendingRegistrationDto()
            {
                Password = "password",
                Username = "username",
                Email = "email@gmail.com"
            };


            PendingRegistration AddedPendingRegistrationEntity=null;


            userRepository.Setup(x => x.CheckUserName(pendingregistrationdto.Username)).ReturnsAsync(false);
            userRepository.Setup(x => x.CheckEmail(pendingregistrationdto.Email)).ReturnsAsync(false
                );
            PendingregistrationsRepository.Setup(x => x.CheckUserName(pendingregistrationdto.Username)).ReturnsAsync(false
                );

            PendingregistrationsRepository.Setup(x => x.Add(It.IsAny<PendingRegistration>())).Callback<PendingRegistration>((pendingregistration =>
            {

                AddedPendingRegistrationEntity = pendingregistration;

            }));

            Ipasswordhasher.Setup(x => x.HashPassword(It.IsAny<UserProfile>(), pendingregistrationdto.Password)).Returns("fake-password-hash");

            EmailService.Setup(x => x.SendVerificationEmailAsync(It.IsAny<string>(), It.IsAny<string>())).Callback<string, string>((email, link) =>
            {

                Email = email;

            });

            Option.Setup(x => x.Value.BaseUrl).Returns("test@gmail.com");



            //Act

            var registerservice = new RegisterService(usermanager, PendingregistrationsRepository.Object, EmailService.Object, userRepository.Object, Option.Object);

            await registerservice.RegisterProcess(pendingregistrationdto);

            //Assert

            EmailService.Verify(x => x.SendVerificationEmailAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once());


            Assert.Equal(Email, pendingregistrationdto.Email);

            Assert.NotNull(AddedPendingRegistrationEntity);

            Assert.Equal(pendingregistrationdto.Username, AddedPendingRegistrationEntity.Username);
            Assert.Equal(pendingregistrationdto.Email, AddedPendingRegistrationEntity.Email);

            Assert.NotNull(AddedPendingRegistrationEntity.PasswordHash);

            Assert.NotNull(AddedPendingRegistrationEntity.Token);

            Assert.NotEqual(pendingregistrationdto.Password, AddedPendingRegistrationEntity.PasswordHash);

            Assert.Equal("fake-password-hash", AddedPendingRegistrationEntity.PasswordHash);

            userRepository.Verify(x => x.CheckEmail(pendingregistrationdto.Email), Times.Once());

            userRepository.Verify(x => x.CheckUserName(pendingregistrationdto.Username), Times.Once());

            PendingregistrationsRepository.Verify(x => x.Add(It.IsAny<PendingRegistration>()), Times.Once());

        
            PendingregistrationsRepository.Verify(x => x.SaveChanges(), Times.Once());

            PendingregistrationsRepository.Verify(x => x.CheckUserName(pendingregistrationdto.Username), Times.Once());


        }

        [Fact]
        public async Task RegisterProcess_ShouldThrowException_WhenUserNameIsBeingReceivedByOtherElse()
        {
            //arrange

            var PendingregistrationsRepository = new Mock<IPendingRegistrationRepository>();

            var EmailService = new Mock<IEmailService>();

            var userRepository = new Mock<IUserRepository>();

            var Ipasswordhasher = new Mock<IPasswordHasher<UserProfile>>();

            var IuserStore = new Mock<IUserStore<UserProfile>>();

            var Option = new Mock<IOptions<UrlInfo>>();


 
            var usermanager = new UserManager<UserProfile>(IuserStore.Object, null, passwordHasher: Ipasswordhasher.Object, null, null, null, null, null, null);


            var pendingregistrationdto = new PendingRegistrationDto()
            {
                Password = "password",
                Username = "username",
                Email = "email@gmail.com"
            };

            PendingregistrationsRepository.Setup(x => x.CheckUserName(pendingregistrationdto.Username)).ReturnsAsync(false);

            PendingregistrationsRepository.Setup(x => x.CheckEmail(pendingregistrationdto.Email)).ReturnsAsync(true);

            userRepository.Setup(x => x.CheckUserName(pendingregistrationdto.Username)).ReturnsAsync(false);
            userRepository.Setup(x => x.CheckEmail(pendingregistrationdto.Email)).ReturnsAsync(false
                );

            PendingregistrationsRepository.Setup(x => x.DeleteToken(pendingregistrationdto.Email)).ReturnsAsync(1);



            //act
            var registerservice = new RegisterService(usermanager, PendingregistrationsRepository.Object, EmailService.Object, userRepository.Object, Option.Object);


            await registerservice.RegisterProcess(pendingregistrationdto);

            //assert


            PendingregistrationsRepository.Verify(x=>x.DeleteToken(pendingregistrationdto.Email),Times.Once());

            EmailService.Setup(x=>x.SendVerificationEmailAsync(It.IsAny<string>(),It.IsAny<string>()));

            userRepository.Verify(x => x.CheckEmail(pendingregistrationdto.Email), Times.Once());

            userRepository.Verify(x => x.CheckUserName(pendingregistrationdto.Username), Times.Once());

        }




    }
}
