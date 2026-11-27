using Marvin.Cache;
using Microsoft.AspNetCore.OutputCaching;
namespace PromptChallenge
{
    public static class ResponseCaching
    {


        public  static void ConfigureOutResponseCaching(this WebApplicationBuilder webApplicationBuilder)
        {

            webApplicationBuilder.Services.AddOutputCache(configureOptions =>
            {

                configureOptions.AddPolicy("LeaderBoard", build =>
                {

                    build.Expire(TimeSpan.FromSeconds(5));
                    build.SetCacheKeyPrefix("CurrentPage");

                });



            });
        }
    }
}
