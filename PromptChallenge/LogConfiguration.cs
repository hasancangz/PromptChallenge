using Serilog;

namespace PromptChallenge
{
    public static class LogConfiguration
    {


        public static void SeriLogConfiguration(this WebApplicationBuilder builder)
        {

            builder.Configuration.AddJsonFile("Serilog.json",optional:false,reloadOnChange:true);

            //reloadOnChange means that it would reloads the changes automatically if there was any changes while app runs.
            //optional means that app will throw an exception if "serilog.json" doesnt exists

               Serilog.Debugging.SelfLog.Enable(msg => Console.Error.WriteLine(msg));

            Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).Enrich.FromLogContext()
            .Enrich.WithEnvironmentName()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithCorrelationId()
            .Enrich.WithProperty("App", "PromptChallenge").WriteTo.Seq("http://localhost:5341").CreateLogger();

          

            builder.Host.UseSerilog(Log.Logger);


        }

    }
}
