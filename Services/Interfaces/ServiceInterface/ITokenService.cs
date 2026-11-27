using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces.ServiceInterface
{
    public interface ITokenService
    {

        Task<string> GenerateAuthenticationToken(string Id);

    }
}
