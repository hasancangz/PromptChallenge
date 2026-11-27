using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Interfaces
{
    public interface IBaseRepositroy<T>
    {

        public  Task SaveChanges();

        public Task Add(T entity);
     

    }
}
