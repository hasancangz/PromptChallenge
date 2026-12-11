using Persistence.Context;
using Persistence.Transaction.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.EntityFrameworkCore.Storage;

namespace Persistence.Transaction
{
    public class EFTransaction:ITransaction,IDisposable
    {

        private readonly IDbContextTransaction dbTransaction;

         

        public EFTransaction(IDbContextTransaction dbTransaction)
        {
            this.dbTransaction = dbTransaction;   
           
            
           
        }

        public async Task Commit()
        {

            if (dbTransaction != null) 
                dbTransaction.Commit();

        }
        public async Task RollBack()
        {
            if (dbTransaction != null)
                dbTransaction.Rollback();

        }

        void IDisposable.Dispose()
        {
            if (dbTransaction != null)
                dbTransaction.Dispose();
        }
    }
}
