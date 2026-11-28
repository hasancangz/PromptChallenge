using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Persistence.Context;
using Persistence.Interfaces;
using Persistence.Repository;
using PromptChallengeTest.IntergrationTest;
using Services.DTO;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace PromptChallengeTest.AuthenticationTest
{
    public class LoginIntegrationTest:IDisposable
    {

        private readonly DbContextPR dbContextPR;

        private readonly IServiceScope serviceScope;

        private readonly HttpClient httpClient;
        private readonly CustomWebApplicationFactory2 customWebApplicationFactory2;

        private UserManager<UserProfile> userManager;

        private IOptions<TokenInformation> tokenInformation;


        private IRefreshTokenRepository refreshTokenRepository;

        private SessionRepository sessionRepository;

        public LoginIntegrationTest()
        {

           var  SqlLiteConnection = new SqliteConnection("Data Source=:memory:");

            customWebApplicationFactory2 = new CustomWebApplicationFactory2(SqlLiteConnection);

            httpClient = customWebApplicationFactory2.CreateClient();

            serviceScope = customWebApplicationFactory2.Services.CreateScope();

            dbContextPR=serviceScope.ServiceProvider.GetRequiredService<DbContextPR>();

            tokenInformation = serviceScope.ServiceProvider.GetRequiredService<IOptions<TokenInformation>>();

            userManager=serviceScope.ServiceProvider.GetRequiredService<UserManager<UserProfile>>();

            dbContextPR.Database.EnsureCreated();
   
        }


        [Fact]

        public async Task LoginAsync_ShouldCreateJwtToken_WhenLoginDetailsAreTrue()
        {
            var userprofile=await AddAnUsertoDatabase();

  

            var stringcontext = new StringContent(JsonSerializer.Serialize(userprofile),Encoding.UTF8,"application/json");


            var httpResponseMessage = await httpClient.PostAsync("Authentication/login",stringcontext);

           var Token=await httpResponseMessage.Content.ReadAsStringAsync();

            var cookies = httpResponseMessage.Headers
        .GetValues("Set-Cookie");

            var refreshCookie = cookies.First(x =>
                x.StartsWith("RefreshToken="));

            var sessionCookie = cookies.First(x =>
                x.StartsWith("SessionId="));

            var refreshtoken = refreshCookie.Split(";")[0].Split("=")[1];

            var cookieSessionId = sessionCookie.Split(";")[0].Split("=")[1];

            Guid sessionId;

            Guid.TryParse(cookieSessionId, out sessionId);


            Console.WriteLine(sessionId);

            var user = await dbContextPR.Users.Include(x => x.RefreshTokenSessions.Where(c => c.Id == sessionId)).ThenInclude(x => x.RefreshTokens.Where(x => x.TokenHash == refreshtoken)).FirstOrDefaultAsync(x=>x.UserName==userprofile.Username);

            Assert.NotNull(user);


            var Userssession = user.RefreshTokenSessions.FirstOrDefault();

            Assert.NotNull(Userssession);


            var userrefresh = Userssession.RefreshTokens.FirstOrDefault();



            Assert.NotNull(userrefresh);



            Assert.Equal(refreshtoken,userrefresh.TokenHash);
            Assert.Equal(sessionId,Userssession.Id);
            Assert.Null(userrefresh.RevokedAt);
            Assert.True(httpResponseMessage.IsSuccessStatusCode);
            Assert.NotNull(Token);            
            Assert.NotEmpty(Token);
          
  
        }




        [Fact]
        public async Task LoginAsync_ShouldBeNull_WhenLoginDetailsAreFalse()
        {
            var userprofile=await AddAnUsertoDatabase();

            //userprofile.Username = "Changed";

            var stringcontext = new StringContent(JsonSerializer.Serialize(userprofile),Encoding.UTF8,"application/json");


            var httpResponseMessage = await httpClient.PostAsync("Authentication/login",stringcontext);

            var  cookies = httpResponseMessage.Headers?.TryGetValues("Set-Cookie",out var b);

     

            var user = await dbContextPR.Users.Include(x => x.RefreshTokenSessions).ThenInclude(x => x.RefreshTokens).FirstOrDefaultAsync(x => x.UserName == userprofile.Username);

            var session = user?.RefreshTokenSessions?.FirstOrDefault();

            var Userrefreshtoken = session?.RefreshTokens.FirstOrDefault();


            Assert.Null(user);
            Assert.False(cookies);
            Assert.Null(session);
            Assert.Null(Userrefreshtoken);
            Assert.False(httpResponseMessage.IsSuccessStatusCode);
        }
      

        

     
        private async Task<LoginDto> AddAnUsertoDatabase()
        {


            var userprofile = new UserProfile()
            {
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = true,
                LockoutEnabled = true,
                AccessFailedCount = 0,
                UserName = "Hasancan888",
                EmailConfirmed = true,
                Email = "f@gmail.com",
                ChosenTechnologies = new ChosenTechnologs()
                {
                    BackendTechonolgy = Domain.TechnologiesEnums.BackendFramework.AspNetCore,
                    ORMTechnology = Domain.TechnologiesEnums.ORMTechnologies.Hibernate,
                    ProgramingTechnology = Domain.TechnologiesEnums.ProgrammingLanguages.C,
                    SQLTechnology = Domain.TechnologiesEnums.SqlTechnologies.Oracle
                }


            };


            var identityresult=await userManager.CreateAsync(userprofile,"Hasancan888!");




            var user = await userManager.FindByNameAsync(userprofile.UserName);

            return new LoginDto()
            {
                Username = user.UserName,
                Password = "Hasancan888!"
            };

        }

        public void Dispose()
        {

            serviceScope.Dispose();
            httpClient.Dispose();

            customWebApplicationFactory2.Dispose();

        }

    }
}
