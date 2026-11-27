using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;


namespace PromptChallengeTest.IntergrationTest
{
    public class GameApiTestWithSqlLiteServer:IClassFixture<CustomWebApplicationFactory>,IDisposable
    {
        //ctordan DI veriyor 
        //Iclassfixture nedir 
        //neden test ortamındaki DI otomaitk vermez
        private readonly HttpClient httpClient;

        private readonly DbContextPR dbContextPR;

        private readonly IServiceScope serviceScope;

        public GameApiTestWithSqlLiteServer(CustomWebApplicationFactory webApplicationFactory)
        {
            
            httpClient=webApplicationFactory.CreateClient();

             serviceScope = webApplicationFactory.Services.CreateScope();

            dbContextPR=serviceScope.ServiceProvider.GetRequiredService<DbContextPR>();

            dbContextPR.Database.EnsureCreated();

        }

        [Fact] 
        public void usercheck()
        {
            var user = dbContextPR.Set<UserProfile>().Add(new UserProfile() { UserName = "hasan", Id = "55", EmailConfirmed = false, PhoneNumberConfirmed = false, TwoFactorEnabled = false, LockoutEnabled = false, AccessFailedCount = 0 });

            Console.WriteLine(9);

            var userr = dbContextPR.Set<UserProfile>().Find("55");
        }

        public void Dispose()
        {
            serviceScope.Dispose();
            httpClient.Dispose();
        }
    }
}
