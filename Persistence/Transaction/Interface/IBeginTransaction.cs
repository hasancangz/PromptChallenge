using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Transaction.Interface
{
    public interface IBeginTransaction
    {

        public  Task<ITransaction> BeginTransaction();

    }
}
