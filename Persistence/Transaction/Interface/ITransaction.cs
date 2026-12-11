using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Transaction.Interface
{
    public interface ITransaction
    {

        public Task Commit();
        public Task RollBack();

    }
}
