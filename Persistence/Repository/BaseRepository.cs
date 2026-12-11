using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repository
{
    public  abstract class BaseRepository<TEntity>:IBaseRepositroy<TEntity> where TEntity : class
    {

        protected DbContextPR dbContext;
        protected BaseRepository(DbContextPR dbContext)
        {
            this.dbContext = dbContext;

           
        }

        protected IQueryable<TEntity> GetQuery()
        {

            return dbContext.Set<TEntity>().AsQueryable<TEntity>(); 
        }

        public async Task SaveChanges()
        {

            await dbContext.SaveChangesAsync();
        }

        public async Task Add(TEntity entity)
        {

            await dbContext.AddAsync<TEntity>(entity);
        }



    }
}
