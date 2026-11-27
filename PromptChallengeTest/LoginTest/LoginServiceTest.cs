using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Moq;
using Services.CustomServices;
using Services.Exceptions;
using Services.Interfaces;
using Services.Interfaces.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Text;

namespace PromptChallengeTest.LoginTest
{
    public class LoginServiceTest
    {


        private Mock<IUserRoleStore<UserProfile>> GetIuserRoleStore(Mock<IUserStore<UserProfile>> IuserStore)
        {

            return IuserStore.As<IUserRoleStore<UserProfile>>();
        }
        private Mock<IUserPasswordStore<UserProfile>> GetIuserPasswordStore(Mock<IUserStore<UserProfile>> IuserStore)
        {

            return IuserStore.As<IUserPasswordStore<UserProfile>>();
        }
        private Mock<IUserClaimStore<UserProfile>> GetIuserClaimStore(Mock<IUserStore<UserProfile>> IuserStore)
        {

            return IuserStore.As<IUserClaimStore<UserProfile>>();
        }
        private Mock<IUserStore<UserProfile>> GetIuserStore()
        {

            return new Mock<IUserStore<UserProfile>>();
        }

        [Fact]
        public async Task Login_ShouldReturnException_WhenInvalidUserName()
        {

             UserProfile userProfile = new UserProfile();

            userProfile = null;

            var IuserStore = GetIuserStore();

            var tokenservice = new Mock<ITokenService>();

            var refreshtokenservice = new Mock<IRefreshTokenService>();

            IuserStore.Setup(x => x.FindByNameAsync(It.IsAny<string>(), CancellationToken.None)).ReturnsAsync(userProfile);


            var usermanager=new UserManager<UserProfile>(IuserStore.Object,null,null,null,null,null,null,null,null);


            var loginService = new LoginService(usermanager,tokenservice.Object,refreshtokenservice.Object);


            await Assert.ThrowsAsync<NotFoundUser>(async () =>
            {

                await loginService.LoginAsync("hasancan","123456");
            });

            IuserStore.Verify(x => x.FindByNameAsync(It.IsAny<string>(), CancellationToken.None), Times.Once());

            tokenservice.VerifyNoOtherCalls();

            refreshtokenservice.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Login_ShouldReturnException_WhenInvalidPassword()
        {
            var tokenservice = new Mock<ITokenService>();

            var refreshtokenservice = new Mock<IRefreshTokenService>();
            UserProfile userProfile = new UserProfile();

            var Iuserstore = GetIuserStore();

            var usermanagermoq=new Mock<UserManager<UserProfile>>(Iuserstore.Object, null, null, null, null, null, null, null, null);

            usermanagermoq.Setup(x => x.FindByNameAsync(It.IsAny<string>())).ReturnsAsync(userProfile);

            usermanagermoq.Setup(x => x.CheckPasswordAsync(It.IsAny<UserProfile>(), It.IsAny<string>())).ReturnsAsync(false);


            var loginService = new LoginService(usermanagermoq.Object,tokenservice.Object, refreshtokenservice.Object);


            await Assert.ThrowsAsync<WrongPassword>(async () =>
            {

                await loginService.LoginAsync("hasancan","123456");
            });

            usermanagermoq.Verify(x => x.FindByNameAsync(It.IsAny<string>()), Times.Once());

            usermanagermoq.Verify(x => x.CheckPasswordAsync(It.IsAny<UserProfile>(), It.IsAny<string>()), Times.Once());



            tokenservice.VerifyNoOtherCalls();

            refreshtokenservice.VerifyNoOtherCalls();



        }

        [Fact]
        public async Task Login_ShouldReturnTokenDto_WhenUserwasConfirmed()
        {
            const string UserId = "5550";


            UserProfile userProfile = new UserProfile() { Id= UserId };

            var Iuserstore = GetIuserStore();

            var tokenservice = new Mock<ITokenService>();

            var refreshtokenservice = new Mock<IRefreshTokenService>();

            const string UserName = "Hasan Can";
            const string Password = "123456";
            const string TestAuthenticationToken = "NXDBSKsadadsad4+^%^!+Ewsmakcmsjcnacşosna";
            const string TestRefreshToken = "gsfdDsxMKX+^'DSDKMASCSZC";

             Guid SessionId = Guid.NewGuid();



            var usermanagermoq=new Mock<UserManager<UserProfile>>(Iuserstore.Object, null, null, null, null, null, null, null, null);

            usermanagermoq.Setup(x => x.FindByNameAsync(It.IsAny<string>())).ReturnsAsync(userProfile);

            usermanagermoq.Setup(x => x.CheckPasswordAsync(It.IsAny<UserProfile>(), It.IsAny<string>())).ReturnsAsync(true);

            tokenservice.Setup(x => x.GenerateAuthenticationToken(userProfile.Id)).ReturnsAsync(TestAuthenticationToken);

            refreshtokenservice.Setup(x => x.GetRefreshTokenAndSessionId(userProfile.Id)).ReturnsAsync((TestRefreshToken,SessionId));


            var loginService = new LoginService(usermanagermoq.Object, tokenservice.Object, refreshtokenservice.Object);


            var response = await loginService.LoginAsync(UserName, Password);


            Assert.Equal(TestAuthenticationToken,response.AuthenticationToken);

            Assert.Equal(TestRefreshToken,response.RefreshToken);

            

            Assert.Equal(response.SessionId, SessionId);



            usermanagermoq.Verify(x => x.FindByNameAsync(It.IsAny<string>()), Times.Once());

            usermanagermoq.Verify(x => x.CheckPasswordAsync(It.IsAny<UserProfile>(), It.IsAny<string>()), Times.Once());


            tokenservice.Verify(x => x.GenerateAuthenticationToken(userProfile.Id), Times.Once());


            refreshtokenservice.Verify(x => x.GetRefreshTokenAndSessionId(userProfile.Id), Times.Once());
        }


    }
}
