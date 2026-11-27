using Castle.Core.Logging;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Services.AI.GeminiService;
using Services.AI.ResponseModels;
using Services.DTO;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using Xunit;
namespace PromptChallengeTest.AITest
{
    public class GeminiTest
    {

        public class MockHttpMessageHandler : HttpMessageHandler
        {

            public string httpRequestMessage;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {

                httpRequestMessage = request.RequestUri.ToString();

                var response = new HttpResponseMessage()
                {
                            Content = new StringContent("{\n" +
                 "  \"candidates\": [\n" +
                 "    {\n" +
                 "      \"content\": {\n" +
                 "        \"parts\": [\n" +
                 "          {\n" +
                 "            \"text\": \"{\\n" +
                 "\\\"scenario\\\": \\\"A digital asset management and document transcoding platform handles asynchronous media conversion requests. Users upload large files, which are processed via background workers orchestrated through an ASP.NET Core API controller, a transcoding service layer, and a shared repository structure. The system manages job states, resource allocation pools, and external storage integrations.\\\",\\n" +
                 "\\\"errorCount\\\": 5\\n" +
                 "}\"\n" +
                 "          }\n" +
                 "        ]\n" +
                 "      }\n" +
                 "    }\n" +
                 "  ]\n" +
                 "}"
                 ,Encoding.UTF8,"application/json"),
                            StatusCode=HttpStatusCode.OK
                };

                return Task.FromResult(response);


              
            }
        }



        [Fact]
        public async Task GenerateContentAsync_ValidResponse_ReturnsScenario()
        {
          



            var mockhandler = new MockHttpMessageHandler();


            var loggermock = new Mock<ILogger<GeminiClient>>();

            var httpclient = new HttpClient(mockhandler) { BaseAddress=new Uri("https://www.example.com")};

            

            var geminiservice = new GeminiClient(httpclient,loggermock.Object);



            var serviceresponse = await geminiservice.GenerateContentAsync<CreatingQuestionResult>("", new CancellationToken());


            Assert.NotNull(serviceresponse.Scenario);
            Assert.Equal("https://www.example.com/", mockhandler.httpRequestMessage);

            
        }

    }
}
