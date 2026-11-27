using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace PromptChallenge
{
    public static class GetConnectionStrg
    {


        public static void DbConfiguration(this WebApplicationBuilder webApplicationBuilder)
        {


            const string Connection = "DefaultConnection";

            webApplicationBuilder.Services.AddDbContext<DbContextPR>(dbcontextbuilder=>dbcontextbuilder.UseSqlServer(webApplicationBuilder.Configuration.GetConnectionString(Connection)));




        }
    }
}            
