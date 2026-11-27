using Services.AI.ResponseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IAIClient
    {
        public Task<T> GenerateContentAsync<T>(string prompt, CancellationToken cancellationToken);


    }
}
