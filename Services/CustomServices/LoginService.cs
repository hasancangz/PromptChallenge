using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Services.DTO;
using Services.Exceptions;
using Services.Interfaces;
using Services.Interfaces.ServiceInterface;


namespace Services.CustomServices
{
    public class LoginService:ILoginService
    {
        private readonly UserManager<UserProfile> userManager;
        private readonly ITokenService tokenService;
        //I
        private readonly IRefreshTokenService refreshTokenService;

        public LoginService(UserManager<UserProfile> userManager, ITokenService tokenservice, IRefreshTokenService refreshTokenService)
        {
            this.userManager = userManager;
            this.tokenService = tokenservice;
            this.refreshTokenService = refreshTokenService;
        }


        public async Task<AuthenticationTokenDto> LoginAsync(string username,string password)
        {
            var user = await userManager.FindByNameAsync(username);

            if (user == null)
                throw new NotFoundUser();


            var checkpassword = await userManager.CheckPasswordAsync(user, password);

            if (!checkpassword)
                throw new WrongPassword();


            return await TokenProcess(user.Id);
        }
        public async Task<AuthenticationTokenDto> LoginAsync(string Id)
        {


            return await TokenProcess(Id);


        }
        private async Task<AuthenticationTokenDto> TokenProcess(string Id)
        {

            var token = await tokenService.GenerateAuthenticationToken(Id);

            var RefreshTokenAndSessionId = await refreshTokenService.GetRefreshTokenAndSessionId(Id);


            return new AuthenticationTokenDto()
            {
                AuthenticationToken = token,
                RefreshToken = RefreshTokenAndSessionId.RefreshToken,
                SessionId = RefreshTokenAndSessionId.SessionId
            };

        }
        
        public async Task<AuthenticationTokenDto>  RefreshTokenAsync(string CurrentRefreshToken,Guid sessionId)
        {

            var RefreshProcessWithUserId = await refreshTokenService.GetRefreshTokenAndSessionId(sessionId,CurrentRefreshToken);

            var token= await tokenService.GenerateAuthenticationToken(RefreshProcessWithUserId.UserId);




            return new AuthenticationTokenDto()
            {
                AuthenticationToken = token,
                RefreshToken = RefreshProcessWithUserId.RefreshToken,
                SessionId = RefreshProcessWithUserId.SessionId
            };


        }




    }
}
