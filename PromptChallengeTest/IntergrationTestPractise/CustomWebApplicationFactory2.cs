using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Hosting;

namespace PromptChallengeTest.IntergrationTest
{
    public class CustomWebApplicationFactory2 : WebApplicationFactory<Program>
    {
        private SqliteConnection Connection;

        public CustomWebApplicationFactory2(SqliteConnection sqliteConnection)
        {
            this.Connection = sqliteConnection;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {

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
