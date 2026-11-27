using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IUserInformation
    {

        public  Task<IEnumerable<UserProfileDTO>> GetProfile(string Id);

    }
}
