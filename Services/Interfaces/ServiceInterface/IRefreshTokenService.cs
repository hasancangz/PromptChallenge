using System;
using System.Collections.Generic;
using System.Text;
using Services.DTO;

namespace Services.Interfaces.ServiceInterface
{
    public interface IRefreshTokenService
    {

        Task<(string RefreshToken, Guid SessionId)> GetRefreshTokenAndSessionId(string UserId);
        Task<RefreshProcessDtoWithUserId> GetRefreshTokenAndSessionId(Guid sessionId, string refreshtoken);


    }
}
