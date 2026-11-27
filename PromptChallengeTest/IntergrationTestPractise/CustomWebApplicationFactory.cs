using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;


namespace PromptChallengeTest.IntergrationTest
{
    public class CustomWebApplicationFactory:WebApplicationFactory<Program>
    {
        private SqliteConnection Connection;
 
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
             Connection = new SqliteConnection("Data Source=:memory:");

            Connection.Open();

            builder.ConfigureTestServices(servicesConfiguration =>
            {

                var descriptor = servicesConfiguration.FirstOrDefault(servicedescriptor => servicedescriptor.ServiceType == typeof(DbContextOptions<DbContextPR>));

                if (descriptor != null)
                {
                    servicesConfiguration.RemoveAll<DbContextPR>();

                    servicesConfiguration.RemoveAll<DbContextOptions<DbContextPR>>();

                    servicesConfiguration.RemoveAll<
                        IDbContextOptionsConfiguration<DbContextPR>>();
                }

                servicesConfiguration.AddDbContext<DbContextPR>(optionsAction => optionsAction.UseSqlite(Connection));
            });

        }

        protected override void Dispose(bool disposing)
        {
            Connection.Dispose();

            base.Dispose(disposing);
        }
    }
}
