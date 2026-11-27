using Persistence.FiltersDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence

{
    public  class PagedList<T>:List<T>
    {

        public MetaData MetaData { get; private set; }


        public  PagedList(IEnumerable<T> collection,BaseQuery baseQuery) : base(collection)
        {
            CreatingMetaData(collection,baseQuery);
        }

        public void CreatingMetaData(IEnumerable<T> values,BaseQuery baseQuery)
        {

            MetaData = new MetaData()
            {
                CurrentPage=baseQuery.CurrentPage,
                Count=values.Count(),

            };

        }

        public static PagedList<T> MapToPagedList(IEnumerable<T> collection, BaseQuery baseQuery)
        {

            return new PagedList<T>(collection, baseQuery);

        }





    }
}
