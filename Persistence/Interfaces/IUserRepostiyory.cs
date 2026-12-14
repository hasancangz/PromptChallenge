using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.FiltersDTO;
using Persistence.QueryDTO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Interfaces
{
    public interface IUserRepository
    {
        public  Task<IEnumerable> Technology(string Id, ChallengeCategory challengeCategory);

        public  Task<IEnumerable<DtoForLeaderBoard>> GetUserForLeaderBoard(BaseQuery baseQuery);


        public Task<IEnumerable<UserProfile?>> GetUserProfile(string Id);


        public Task<bool> CheckUserName(string username);

        public Task<bool> CheckEmail(string email);
 




    }
}
