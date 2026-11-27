using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence
{
    public record MetaData
    {

        public int PageSize { get { return 10; } }
        public int CurrentPage { get; set; }
        public double MaxPage { get { return Math.Ceiling((double)Count / PageSize); } }
        public int Count { get; set; }
        public bool PreviousPage { get { return CurrentPage > 1; } }
        public bool NextPage { get { return CurrentPage < MaxPage; } }
    }
}
