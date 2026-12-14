using Domain.Entities;
using Domain.Enums;
using Persistence.QueryDTO;
using Domain.TechnologiesEnums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Text;
using Persistence.Context;
using Domain.Dto;
using Persistence.FiltersDTO;
using Persistence.Interfaces;

namespace Persistence.Repository
{
    public class UserRepository : BaseRepository<UserProfile>,IUserRepository
    {



        public UserRepository(DbContextPR dbContext) : base(dbContext)
        { 
        }

        private IQueryable<UserProfile> SearchingById(string Id)
        {
            return dbContext.Set<UserProfile>().Where(x => x.Id == Id);
        }

  

        public  async Task<IEnumerable>Technology(string Id,ChallengeCategory challengeCategory)
        {

          return challengeCategory switch
            {

                ChallengeCategory.SQL => await SearchingById(Id).Select(x => new SqlQuery() { SqlTech = x.ChosenTechnologies.SQLTechnology }).ToListAsync(),

                ChallengeCategory.Backend => await SearchingById(Id).Select(x => new BackendQuery() { BackendFramework = x.ChosenTechnologies.BackendTechonolgy }).ToListAsync(),

                ChallengeCategory.ProgrammingLanguage => await SearchingById(Id).Select(x => new ProgramingQuery() { ProgrammingLanguage = x.ChosenTechnologies.ProgramingTechnology }).ToListAsync(),

                ChallengeCategory.ORM => await SearchingById(Id).Select(x => new OrmQuery() { OrmTech = x.ChosenTechnologies.ORMTechnology }).ToListAsync()
 
                // null eklemesi

            };
            
        }

        public async Task<IEnumerable<DtoForLeaderBoard>> GetUserForLeaderBoard(BaseQuery baseQuery)
        {

            return await GetQuery().Skip((baseQuery.CurrentPage - 1) * 10).Take(baseQuery.PageSize).Select(user =>new DtoForLeaderBoard
            {

                UserName = user.UserName,
                Score = user.EvaluvatedPrompts.Sum(x => x.Score)
                
            }).AsNoTracking().OrderByDescending(user=>user.Score).ToListAsync();
        }


        public async Task<IEnumerable<UserProfile?>> GetUserProfile(string Id)
        {


            return await SearchingById(Id).ToListAsync();

        }

        public async Task<bool> CheckUserName(string username)
        {


            return await GetQuery().AnyAsync(x => x.UserName == username);

        }

        public async Task<bool> CheckEmail(string email)
        {


            return await GetQuery().AnyAsync(x => x.Email == email);

        }






    }
}
