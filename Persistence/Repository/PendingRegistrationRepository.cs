using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repository
{
    public class PendingRegistrationRepository : BaseRepository<PendingRegistration>,IPendingRegistrationRepository
    {
        public PendingRegistrationRepository(DbContextPR dbContext) : base(dbContext)
        {
        }


        public async Task<bool> CheckUserName(string username)
        {

            return await GetQuery().AnyAsync(x => x.Username == username);

        }
        public async Task<bool> CheckEmail(string email)
        {

            return await GetQuery().AnyAsync(x => x.Email == email);
        }

        public async Task<int> DeleteToken(string token)
        {

            

            return await GetQuery().Where(x => x.Token == token).ExecuteDeleteAsync();
        }

        public async Task<PendingRegistration?> CheckToken(string token,string email)
        {

            return await GetQuery().FirstOrDefaultAsync(x => x.Token == token && x.Email == email && x.ExpiredTime > DateTime.UtcNow);
        }




    }
}
