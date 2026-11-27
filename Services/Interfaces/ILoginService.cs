using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface ILoginService
    {
         Task<TokenDto> LoginAsync(string username, string password);
         Task<TokenDto> RefreshTokenAsync( string CurrentRefreshToken, Guid sessionId);


    }
}
