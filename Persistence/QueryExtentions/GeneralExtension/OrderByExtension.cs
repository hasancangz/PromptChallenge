using System;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Text;

namespace Persistence.QueryExtentions.GeneralExtension
{
    public static class OrderByExtension
    {


        public static IQueryable<TEntity> CustomOrderBy<TEntity>(this IQueryable<TEntity> IQuery, string order,bool? isdesc) where TEntity : class
        {


            if (order is null)
                return IQuery;


            var getnameprop = typeof(TEntity).GetProperty(order);

            if (getnameprop is null) return IQuery;


            if (isdesc==true)
            {

                const string desc = "desc";

                var orderBY = string.Join(" ", getnameprop.Name, desc);

                return IQuery.OrderBy(orderBY);
            }

            return IQuery.OrderBy(getnameprop.Name);


        }


    }
}
