using Microsoft.Extensions.Logging;
using Services.AI.RequestModels;
using Services.AI.ResponseModels;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Services.AI.GeminiService
{
    // Normal API'ler JSON'u doğrudan dönebilir; Gemini ise üretilen JSON metnini kendi yanıt zarfındaki text alanına koyar.
    public sealed class GeminiClient : IAIClient
    {


        private static JsonSerializerOptions opt = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };


        private readonly HttpClient _httpClient;

        private readonly ILogger<GeminiClient> _logger;

        public GeminiClient(HttpClient httpClient, ILogger<GeminiClient> logger)
        {
            this._httpClient = httpClient;
            this._logger = logger;

        }


        // Önce Gemini'nin dış yanıt JSON'undan text alınır; ardından bu metindeki iç JSON, hedef C# tipine dönüştürülür.
        public async Task<Y> GenerateContentAsync<Y>(string prompt, CancellationToken cancellationToken)
        {
           
            var requestbody = GeminiRequestFactory.CreateRequest(prompt);

            //body
            var stringcontent = new StringContent(JsonSerializer.Serialize(requestbody, opt), Encoding.UTF8, "application/json");


            // response, HTTP durum kodu/başlıklar ve Content gövdesini taşıyan HttpResponseMessage'dır.
            var response = await _httpClient.PostAsync("", stringcontent, cancellationToken);


            // Content gövdesi okunur; ReadAsStringAsync dış Gemini JSON'unun tamamını C# string'i olarak verir.
            var responsebody = await response.Content.ReadAsStringAsync();


            if (!response.IsSuccessStatusCode)
            {

                var errorjson = JsonDocument.Parse(responsebody);

                var message = errorjson.RootElement.GetProperty("error").GetProperty("message").GetString();

                throw new HttpRequestException(message);
            }



            var geminiresponse = JsonSerializer.Deserialize<GeminiResponse>(responsebody,opt);

            if (geminiresponse.Candidates[0].Content.Parts[0].Text == null)
                throw new ArgumentNullException("Text property is null");


            // İç metin JSON ise dış JSON'da \"{\\\"name\\\":...}\" olarak kaçışlı görünür; GetValue<string>() bunu tırnaksız/kaçışsız gerçek string olarak verir.



            // text içindeki JSON metni, istenen Y C# tipine deserialize edilir.

           

            var responseAsObject = JsonSerializer.Deserialize<Y>(geminiresponse.Candidates[0].Content.Parts[0].Text, opt);

            return responseAsObject;
        }


        //jsonda dolaima,jsondocumnet,jsonnode 
    }
}