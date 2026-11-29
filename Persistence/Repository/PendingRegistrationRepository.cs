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

        public async Task<int> DeleteToken(string email)
        {

            return await GetQuery().Where(x => x.Email == email).ExecuteDeleteAsync();
        }


    }
}
