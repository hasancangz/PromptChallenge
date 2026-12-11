using Domain.Entities;
using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IAddUser
    {
        public Task<UserProfile> AddUser(UserTemplate userTemplate);

    }
}
