using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Transaction.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Transaction
{
    public class EFBeginTransaction:IBeginTransaction
    {

        private readonly DbContextPR _dbContext;


        public EFBeginTransaction(DbContextPR dbContextPR)
        {
            this._dbContext = dbContextPR;
            
        }


        public async Task<ITransaction> BeginTransaction()
        {

            var transaction=_dbContext.Database.BeginTransaction();

            return new EFTransaction(transaction);
        }
    }
}
