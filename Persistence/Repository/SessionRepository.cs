using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repository
{
    public class SessionRepository : BaseRepository<RefreshTokenSession>
    {
        public SessionRepository(DbContextPR dbContext) : base(dbContext)
        {
        }

        public async Task<RefreshTokenSession?> GetRefreshTokenSession(Guid sessionId)
        {

         
            return await GetQuery().FirstOrDefaultAsync(x => x.Id == sessionId);
        }


    }
}
