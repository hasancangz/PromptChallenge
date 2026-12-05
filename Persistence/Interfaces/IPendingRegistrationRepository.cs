using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Interfaces
{
    public interface IPendingRegistrationRepository:IBaseRepositroy<PendingRegistration>
    {

        public Task<bool> CheckUserName(string username);
        public Task<bool> CheckEmail(string email);

        public Task<int> DeleteToken(string email);

        public  Task<PendingRegistration?> CheckToken(string token, string email);



    }
}
