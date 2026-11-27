using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repository
{
    public class RefreshTokenRepository : BaseRepository<RefreshToken>,IRefreshTokenRepository
    {
        public RefreshTokenRepository(DbContextPR dbContext) : base(dbContext)
        {
        }

        public async Task<RefreshToken?> GetRefreshToken(string refreshtoken,Guid sessionId)
        {


            return await GetQuery().Where(x => x.TokenHash == refreshtoken && x.SessionID==sessionId && x.ExpiresAt>DateTime.UtcNow && x.RevokedAt==null).FirstOrDefaultAsync();


            //x=>x.revokedat==null
        }




    }
}
