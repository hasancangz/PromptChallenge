using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Persistence.Context;
using PromptChallengeTest.IntergrationTest;
using Services.DTO;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PromptChallengeTest.AuthenticationTest
{
    public class RefreshTokenIntegrationTestClass
    {

        private readonly DbContextPR dbContextPR;

        private readonly IServiceScope serviceScope;

        private readonly HttpClient httpClient;
        private readonly CustomWebApplicationFactory2 customWebApplicationFactory2;

        private UserManager<UserProfile> userManager;

        private IOptions<TokenInformation> tokenInformation;

        public RefreshTokenIntegrationTestClass()
        {

            var SqlLiteConnection = new SqliteConnection("Data Source=:memory:");

            customWebApplicationFactory2 = new CustomWebApplicationFactory2(SqlLiteConnection);

            httpClient = customWebApplicationFactory2.CreateClient();

            serviceScope = customWebApplicationFactory2.Services.CreateScope();

            dbContextPR = serviceScope.ServiceProvider.GetRequiredService<DbContextPR>();

            tokenInformation = serviceScope.ServiceProvider.GetRequiredService<IOptions<TokenInformation>>();

            userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<UserProfile>>();

            dbContextPR.Database.EnsureCreated();

        }


        [Fact]

        public async Task RefreshAsync_ShouldRefreshToken_WhenCookiesDetailsAreTrue()
        {

            var Dto = await GetRefreshTokenAndSessionId();

            var tokenHash = HashingRefreshToken(Dto.RefreshToken);


            var session = await dbContextPR.RefreshTokenSessions.Include(x => x.RefreshTokens.Where(x => x.TokenHash == tokenHash)).AsNoTrackingWithIdentityResolution().FirstAsync(x => x.Id == Dto.SessionId);

            Assert.NotNull(session);

            var Currentrefreshtoken = session.RefreshTokens.First(x => x.TokenHash == tokenHash);

            Assert.NotNull(Currentrefreshtoken);

            
            var requesthttp = new HttpRequestMessage(HttpMethod.Post,"authentication/refresh");

            requesthttp.Headers.Add("Cookie", Dto.Cookies);



            var httpresponse = await httpClient.SendAsync(requesthttp);


            Assert.True(httpresponse.IsSuccessStatusCode);

            var token= await httpresponse.Content.ReadAsStringAsync();

            Assert.NotNull(token);

            var cookies=httpresponse.Headers.GetValues("Set-Cookie");

            var RefreshTokenCookie = cookies.FirstOrDefault(x => x.StartsWith("RefreshToken="));

            var SessionIdCookie = cookies.FirstOrDefault(x => x.StartsWith("SessionId="));

            Assert.NotNull(RefreshTokenCookie);
            Assert.NotNull(SessionIdCookie);

            var NewrefreshtokenHash = RefreshTokenCookie.Split(";")[0].Split("=")[1];
            
            var cookieSessionId =SessionIdCookie.Split(";")[0].Split("=")[1];

            Guid sessionId;

          var TryStringToGuid=  Guid.TryParse(cookieSessionId, out sessionId);

            Assert.True(TryStringToGuid);

            var NewtokenHash = HashingRefreshToken(NewrefreshtokenHash);



            var previousrefrehtoken = await dbContextPR.RefreshTokens.FindAsync(Currentrefreshtoken.Id);

            Assert.NotNull(previousrefrehtoken);

            Assert.NotNull(previousrefrehtoken?.RevokedAt);

            Assert.NotEqual(previousrefrehtoken.TokenHash, NewtokenHash);


            var NewRefreshToken = await dbContextPR.RefreshTokens.Include(x => x.RefreshTokenSession).FirstAsync(x => x.TokenHash == NewtokenHash && x.SessionID == sessionId);

            var user = await userManager.FindByNameAsync(Dto.UserName);


            Assert.NotNull(user);
            Assert.NotNull(NewRefreshToken);
            Assert.NotNull(NewRefreshToken.RefreshTokenSession);
            Assert.Null(NewRefreshToken?.RevokedAt);
            Assert.Equal(Dto.SessionId, NewRefreshToken?.SessionID);
            Assert.Equal(user.Id,NewRefreshToken?.RefreshTokenSession.UserId);
        }

        [Fact]
        public async Task Refreshasync_ShouldReturn401_WhenRefreshTokenNull()
        {
            var Dto = await GetRefreshTokenAndSessionId();

            var tokenHash = HashingRefreshToken(Dto.RefreshToken);


            var session = await dbContextPR.RefreshTokenSessions.Include(x => x.RefreshTokens.Where(x => x.TokenHash == tokenHash)).AsNoTrackingWithIdentityResolution().FirstAsync(x => x.Id == Dto.SessionId);

            Assert.NotNull(session);

            var Currentrefreshtoken = session.RefreshTokens.First(x => x.TokenHash == tokenHash);

            Assert.NotNull(Currentrefreshtoken);


            var requesthttp = new HttpRequestMessage(HttpMethod.Post, "authentication/refresh");

            var list = Dto.Cookies.ToList();
            var refresh = list.First(x => x.StartsWith("RefreshToken="));
            list.Remove(refresh);


            requesthttp.Headers.Add("Cookie", list);


            var httpresponse = await httpClient.SendAsync(requesthttp);

            var StatusCode = httpresponse.StatusCode;

            Assert.False(httpresponse.IsSuccessStatusCode);
           

   




        }
        [Fact]
        public async Task Refreshasync_ShouldReturn401_WhenRefreshTokenFalse()
        {
            var Dto = await GetRefreshTokenAndSessionId();

            var tokenHash = HashingRefreshToken(Dto.RefreshToken);


            var session = await dbContextPR.RefreshTokenSessions.Include(x => x.RefreshTokens.Where(x => x.TokenHash == tokenHash)).AsNoTrackingWithIdentityResolution().FirstAsync(x => x.Id == Dto.SessionId);

            Assert.NotNull(session);

            var Currentrefreshtoken = session.RefreshTokens.First(x => x.TokenHash == tokenHash);

            Assert.NotNull(Currentrefreshtoken);


            var requesthttp = new HttpRequestMessage(HttpMethod.Post, "authentication/refresh");

            var list = Dto.Cookies.ToList();

            var refresh = list.FindIndex(x => x.StartsWith("RefreshToken="));

            list[refresh] = "RefreshToken=ösdmkşmgfdsgkfdkigfdg";

            
       

            requesthttp.Headers.Add("Cookie", list);


            var httpresponse = await httpClient.SendAsync(requesthttp);


            Assert.False(httpresponse.IsSuccessStatusCode);

            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, httpresponse.StatusCode);
   




        }

        [Fact]
        public async Task Refreshasync_ShouldReturn401_WhenRefreshToktenRevoked()
        {
            var Dto = await GetRefreshTokenAndSessionId();


            var tokenHash = HashingRefreshToken(Dto.RefreshToken);

            var session = await dbContextPR.RefreshTokenSessions.Include(x => x.RefreshTokens.Where(x => x.TokenHash == tokenHash)).FirstAsync(x => x.Id == Dto.SessionId);

            Assert.NotNull(session);

            var Currentrefreshtoken = session.RefreshTokens.First(x => x.TokenHash == tokenHash);

            Currentrefreshtoken.RevokedAt = DateTime.UtcNow;
           

            dbContextPR.SaveChanges();
            dbContextPR.ChangeTracker.Clear();


            Assert.NotNull(Currentrefreshtoken);


            var requesthttp = new HttpRequestMessage(HttpMethod.Post, "authentication/refresh");
 

            requesthttp.Headers.Add("Cookie", Dto.Cookies);


            var httpresponse = await httpClient.SendAsync(requesthttp);


            Assert.False(httpresponse.IsSuccessStatusCode);
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, httpresponse.StatusCode);






        }

        [Fact]
        public async Task Refreshasync_ShouldRetcurn401_WhenPreviousRefreshToktenWasUsed()
        {
            var Dto = await GetRefreshTokenAndSessionId();

            var tokenHash = HashingRefreshToken(Dto.RefreshToken);


            var session = await dbContextPR.RefreshTokenSessions.Include(x => x.RefreshTokens.Where(x => x.TokenHash == tokenHash)).FirstAsync(x => x.Id == Dto.SessionId);

            Assert.NotNull(session);

            var Currentrefreshtoken = session.RefreshTokens.First(x => x.TokenHash == tokenHash);

         


            Assert.NotNull(Currentrefreshtoken);


            var requesthttp = new HttpRequestMessage(HttpMethod.Post, "authentication/refresh");
 

            requesthttp.Headers.Add("Cookie", Dto.Cookies);


            var httpresponse = await httpClient.SendAsync(requesthttp);


            Assert.True(httpresponse.IsSuccessStatusCode);

            var requesthttp2 = new HttpRequestMessage(HttpMethod.Post, "authentication/refresh");


            requesthttp2.Headers.Add("Cookie", Dto.Cookies);

            var httpresponse2 = await httpClient.SendAsync(requesthttp2);


            Assert.False(httpresponse2.IsSuccessStatusCode);
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, httpresponse2.StatusCode);


        }



        private async Task<RefreshAndSessionDto> GetRefreshTokenAndSessionId()
        {

            var userprofile = await AddAnUsertoDatabase();



            var stringcontext = new StringContent(JsonSerializer.Serialize(userprofile), Encoding.UTF8, "application/json");


            var httpResponseMessage = await httpClient.PostAsync("Authentication/login", stringcontext);

            var Token = await httpResponseMessage.Content.ReadAsStringAsync();

            Assert.NotNull(Token);


            var cookies = httpResponseMessage.Headers
        .GetValues("Set-Cookie");


            Assert.NotEmpty(cookies);


            var refreshCookie = cookies.First(x =>
                x.StartsWith("RefreshToken="));

            var sessionCookie = cookies.First(x =>
                x.StartsWith("SessionId="));

            var refreshtoken = refreshCookie.Split(";")[0].Split("=")[1];

            var cookieSessionId = sessionCookie.Split(";")[0].Split("=")[1];

            Guid sessionId;

            var TryStringToGuid = Guid.TryParse(cookieSessionId, out sessionId);

            Assert.True(TryStringToGuid);


            return new RefreshAndSessionDto() { RefreshToken= refreshtoken, SessionId=sessionId,Cookies=cookies ,UserName=userprofile.Username};

        }

        public record RefreshAndSessionDto()
        {

            public IEnumerable<string> Cookies;
            public string? RefreshToken { get; set; }
            public Guid SessionId { get; set; }
            public string UserName { get; set; }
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


            var identityresult = await userManager.CreateAsync(userprofile, "Hasancan888!");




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

        private  string HashingRefreshToken(string refreshtoken)
        {
            var bytes = Base64Url.DecodeFromChars(refreshtoken);

            var sha256 = SHA256.HashData(bytes);

            var hashtobase64 = Base64UrlEncoder.Encode(sha256);

            return hashtobase64;

        }





    }
}
