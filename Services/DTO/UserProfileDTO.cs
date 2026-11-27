using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTO
{
    public record class UserProfileDTO
    {
        public string UserName { get; init; }
        public double TotalScore { get;init; }




    }
}
