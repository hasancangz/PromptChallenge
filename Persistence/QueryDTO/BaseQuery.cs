using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Persistence.FiltersDTO
{
    public record BaseQuery
   {

        public int PageSize { get { return 10; } }

        [Required]
        public int CurrentPage { get; init; }



   }
}
