using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IExternalService
    {
        public Task<string> RegisterThroughProvider(string credential);

    }
}
