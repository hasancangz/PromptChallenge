using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces.ServiceInterface
{
    public interface IExternalProvider
    {

        public Task<ExternalProviderDto> GetUserInfoFromProvider(string credential);
    }
}
