using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;
using Persistence.Repository;
using Persistence.Interfaces;
using Services.Exceptions;
using Services.Interfaces.ServiceInterface;
using Services.DTO;
using System.Buffers.Text;
using Services.Helpers;

namespace Services.CustomServices
{
    public class RefreshTokenService:IRefreshTokenService
    {


        private readonly UserManager<UserProfile> userManager;
        private readonly IRefreshTokenRepository tokenRepository;
        //Irepo

        private readonly SessionRepository sessionRepository;

        public RefreshTokenService(UserManager<UserProfile> userManager,IRefreshTokenRepository tokenRepository,SessionRepository sessionRepository)
        {
            this.userManager=userManager;
            this.tokenRepository=tokenRepository;
            this.sessionRepository=sessionRepository;
        }

        

        public async Task<(string RefreshToken,Guid SessionId)> GetRefreshTokenAndSessionId(string UserId)
        {

            var NewRefreshtoken = GenerateRefreshToken.CreateRefreshToken();

            var entityrefreshtoken =await CreateEntityRefreshToken(NewRefreshtoken);

           var IdOfSession=await CreateSession(entityrefreshtoken, UserId);

            await tokenRepository.SaveChanges();



            return (NewRefreshtoken, IdOfSession);

        }
        public async Task<RefreshProcessDtoWithUserId> GetRefreshTokenAndSessionId(Guid sessionId,string refreshtoken)
        {

            var tokenHash = GenerateRefreshToken.HashingRefreshToken( refreshtoken);


            var checkrefreshtoken = await tokenRepository.GetRefreshToken(tokenHash, sessionId);

            if (checkrefreshtoken == null)
                throw new NotFoundRefreshTokenException();

            checkrefreshtoken.RevokedAt = DateTime.UtcNow;


            var NewRefreshToken =GenerateRefreshToken.CreateRefreshToken();

            var newentityrefreshtoken = await CreateEntityRefreshToken(NewRefreshToken);

            var session = await sessionRepository.GetRefreshTokenSession(sessionId);

            if (session == null)
                throw new NotFoundRefreshTokenException();

            newentityrefreshtoken.SessionID=sessionId;


            await tokenRepository.SaveChanges();


            return new RefreshProcessDtoWithUserId() { RefreshToken = NewRefreshToken, UserId = session.UserId,SessionId=session.Id };
          

        }

        private async Task<RefreshToken> CreateEntityRefreshToken(string NewRefreshtoken)
        {

            var RefreshToken = new RefreshToken()
            {

                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                Id = Guid.NewGuid(),
                RevokedAt = null,
                TokenHash = GenerateRefreshToken.HashingRefreshToken(NewRefreshtoken),
            };

            await tokenRepository.Add(RefreshToken);

            return RefreshToken;
        }


        private async Task<Guid> CreateSession(RefreshToken refreshToken,string UserId)
        {
            var newguid= Guid.NewGuid();

            var session = new RefreshTokenSession()
            {
                CreatedAt = DateTime.UtcNow,
                Id = newguid,
                UserId = UserId,
                RefreshTokens = new[] { refreshToken },
                LastActiveAt = DateTime.UtcNow,

            };

          await sessionRepository.Add(session);

          return newguid;

        }

       

      

    }
}
