using Domain.Entities;
using Moq;
using Persistence.Interfaces;
using Persistence.Repository;
using Services.CustomServices;
using System;
using System.Collections.Generic;
using System.Text;
using Services.Exceptions;

namespace PromptChallengeTest.RefreshTokenTest
{
    public class RefreshTokenTest
    {

        [Fact]
        public async Task CheckRefreshToken_ShouldThrowException_WhenRefreshTokenNotFound()
        {
            var moq = new Mock<IRefreshTokenRepository>();


            moq.Setup(x => x.GetRefreshToken(It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync((RefreshToken)null);


            var refreshtokenservice = new RefreshTokenService(null, moq.Object, null);

            await Assert.ThrowsAsync<NotFoundRefreshTokenException>(async () =>
               {

                   await refreshtokenservice.GetRefreshTokenAndSessionId(Guid.NewGuid(),"RefreshTokenValue");


               });


            moq.Verify(x => x.Add(It.IsAny<RefreshToken>()), Times.Never());
            moq.Verify(x => x.GetRefreshToken(It.IsAny<string>(), It.IsAny<Guid>()), Times.Once());


        }

        [Fact]
        public async Task CheckRefreshToken_ShouldCreateRefreshToken_WhenRefreshTokenwasConfirmied()
        {
            var moq = new Mock<IRefreshTokenRepository>();

            var sessionId= Guid.NewGuid();

            RefreshToken refreshToken = new RefreshToken()
            {
                 TokenHash="hasancanguzel",
                 SessionID=sessionId

                 
            };
            RefreshToken? capturedToken = null;

            moq.Setup(x => x.Add(It.IsAny<RefreshToken>()))
               .Callback<RefreshToken>(token =>
               {
                   capturedToken = token;
               });

            moq.Setup(x => x.GetRefreshToken(It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(refreshToken);


            var refreshtokenservice = new RefreshTokenService(null, moq.Object, null);

            var generateRefreshToken =await refreshtokenservice.GetRefreshTokenAndSessionId( Guid.NewGuid(), "RefreshTokenValue");


            Assert.NotEqual(refreshToken.TokenHash, generateRefreshToken.RefreshToken);



            moq.Verify(x => x.GetRefreshToken(It.IsAny<string>(), It.IsAny<Guid>()), Times.Once());

            moq.Verify(x => x.Add(It.IsAny<RefreshToken>()), Times.Once());

   

            Assert.Null( capturedToken.RevokedAt);


        }


        [Fact]
        public async Task CheckRefreshToken_ShouldRevokedAtAreaOfPreviousRefreshTokenNotNull_WhenAfterNewRefreshTokenwasGenerated()
        {
            var moq = new Mock<IRefreshTokenRepository>();


            RefreshToken refreshToken = new RefreshToken()
            {
                 TokenHash="hasancanguzel"

            };

            

            moq.Setup(x => x.GetRefreshToken(It.IsAny<string>(), It.IsAny<Guid>())).ReturnsAsync(refreshToken);


            var refreshtokenservice = new RefreshTokenService(null, moq.Object, null);

            var generateRefreshToken =await refreshtokenservice.GetRefreshTokenAndSessionId( Guid.NewGuid(), "RefreshTokenValue");

            Assert.NotNull(refreshToken.RevokedAt);

            moq.Verify(x => x.GetRefreshToken(It.IsAny<string>(), It.IsAny<Guid>()), Times.Once());

            moq.Verify(x => x.Add(It.IsAny<RefreshToken>()), Times.Once());



        }

        [Fact]
        public async Task CheckRefreshToken_ShouldSessionsIdsEqualsEachOther_WhenAfterNewRefreshTokenwasGenerated()
        {
            var moq = new Mock<IRefreshTokenRepository>();


            RefreshToken refreshToken = new RefreshToken()
            {
                 TokenHash="hasancanguzel"

            };

            var refreshTokenValue = "test-refresh-token";
            var sessionId = Guid.NewGuid();
            var userId = "123";


            moq.Setup(x => x.GetRefreshToken(refreshTokenValue,sessionId)).ReturnsAsync(refreshToken);


            var refreshtokenservice = new RefreshTokenService(null, moq.Object, null);

            var generateRefreshToken =await refreshtokenservice.GetRefreshTokenAndSessionId(sessionId,refreshTokenValue);


            Assert.Equal(sessionId, generateRefreshToken.SessionId);

            moq.Verify(x => x.GetRefreshToken(refreshTokenValue,sessionId), Times.Once());

            moq.Verify(x => x.Add(It.IsAny<RefreshToken>()), Times.Once());




        }

      





 
    }
}
