using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Services.DTO;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
namespace PromptChallengeTest.IntergrationTest
{
    public class GameApiTestWithDefaultSqlServer : IClassFixture<WebApplicationFactory<Program>>
    {
        private HttpClient client;



        public GameApiTestWithDefaultSqlServer(WebApplicationFactory<Program> webApplicationFactory)
        {
            client = webApplicationFactory.CreateClient();
        }


        [Fact]
        public async Task creategame()
        {

            var response = await client.GetAsync("UserInformation/profileInformation/1");

            var userinformationdto = await response.Content.ReadFromJsonAsync<UserProfileDTO>();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            Assert.Equal(userinformationdto.UserName, "hasancan");

            Assert.Equal(userinformationdto.TotalScore, 0);
        }




    }
}
