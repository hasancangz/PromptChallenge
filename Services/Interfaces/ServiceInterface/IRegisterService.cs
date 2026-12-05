using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces.ServiceInterface
{
    public interface IRegisterService
    {

        public Task AddVerifiedUser(UserTemplate userTemplate);

        public Task RegisterProcess(PendingRegistrationDto registerDto);

    }
}
