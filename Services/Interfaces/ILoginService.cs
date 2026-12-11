using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface ILoginService
    {
         Task<AuthenticationTokenDto> LoginAsync(string username, string password);
         Task<AuthenticationTokenDto> LoginAsync(string Id);
         Task<AuthenticationTokenDto> RefreshTokenAsync( string CurrentRefreshToken, Guid sessionId);


    }
}
