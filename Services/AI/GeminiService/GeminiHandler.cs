using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Services.AI.GeminiService
{
    public sealed class GeminiHandler:DelegatingHandler
    {
        private readonly GeminiOptions geminiOptions;


        public GeminiHandler(IOptions<GeminiOptions> options)
        {
                
            geminiOptions=options.Value;
        }

        protected async override Task<HttpResponseMessage> SendAsync(HttpRequestMessage httpRequestMessage, CancellationToken cancellationToken)
        {

            httpRequestMessage.Headers.Add("x-goog-api-key", $"{geminiOptions.ApiKey}");

            return await base.SendAsync(httpRequestMessage, cancellationToken);

        }



    }
}
