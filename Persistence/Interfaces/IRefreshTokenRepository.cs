using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Interfaces
{
    public interface IRefreshTokenRepository:IBaseRepositroy<RefreshToken>
    {
        Task<RefreshToken?> GetRefreshToken(string refreshtoken, Guid sessionId);

    }
}
