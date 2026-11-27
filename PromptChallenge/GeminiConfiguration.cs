namespace PromptChallenge
{
    using Microsoft.Extensions.Options;
    using Services.AI.GeminiService;
    using Services.Interfaces;

    public static class GeminiConfiguration
    {



        public static void AddGemini(this WebApplicationBuilder  webApplicationBuilder, IConfiguration configuration)
        {

            webApplicationBuilder.Services.Configure<GeminiOptions>(webApplicationBuilder.Configuration.GetSection("Gemini"));


            
            webApplicationBuilder.Services.AddTransient<GeminiHandler>();


            webApplicationBuilder.Services.AddHttpClient<IAIClient,GeminiClient>((ServiceProvider,HttpClient) =>
            {

                var geminioption=ServiceProvider.GetRequiredService<IOptions<GeminiOptions>>();

                HttpClient.BaseAddress = new Uri(geminioption.Value.Url);

                
            }).AddHttpMessageHandler<GeminiHandler>();


        }

        

    }
}
