using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;
using Microsoft.Data.Sqlite;

namespace PromptChallengeTest.IntergrationTest
{
    public class GameApiTestWithSqlLiteServer2 : IDisposable
    {
        //ctordan DI veriyor 
        //Iclassfixture nedir 
        //neden test ortamındaki DI otomaitk vermez
        private readonly HttpClient httpClient;

        private readonly DbContextPR dbContextPR;

        private readonly SqliteConnection sqliteConnection;

        private readonly CustomWebApplicationFactory2 webApplicationFactory;

        private readonly IServiceScope serviceScope;

        public GameApiTestWithSqlLiteServer2()
        {
            sqliteConnection = new SqliteConnection("Data Source=:memory:");


             webApplicationFactory = new CustomWebApplicationFactory2(sqliteConnection);

            httpClient = webApplicationFactory.CreateClient();


            sqliteConnection.Open();

            serviceScope = webApplicationFactory.Services.CreateScope();

            dbContextPR = serviceScope.ServiceProvider.GetRequiredService<DbContextPR>();

            dbContextPR.Database.EnsureCreated();


        }


        [Fact]
        public void adduser()
        {
            var user = dbContextPR.Set<UserProfile>().Add(new UserProfile() { UserName = "hasan", Id = "55", EmailConfirmed = false, PhoneNumberConfirmed = false, TwoFactorEnabled = false, LockoutEnabled = false, AccessFailedCount = 0 });

       


        }
        [Fact]
        public void usercheck()
        {
            var userr = dbContextPR.Set<UserProfile>().Find("55");

            Assert.Null(userr);

        }

        public void Dispose()
        {
            sqliteConnection.Dispose();
            serviceScope.Dispose();
            httpClient.Dispose();

            webApplicationFactory.Dispose();
        }
    }
}
