using Json.More;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Persistence;
using Serilog;
using Serilog.Core;
using System.Net;
using System.Security.Claims;
using System.Threading.RateLimiting;
using static System.Net.WebRequestMethods;

namespace PromptChallenge
{
    public static class ConfigurationRateLimit
    {


        public static void ConfigureRateLimit(this WebApplicationBuilder webApplicationBuilder)
        {

            webApplicationBuilder.Services.AddRateLimiter(configureOptions =>
            {

                configureOptions.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpcontext =>
                {

                    string partitionkey;
                    int limit;
                    TimeSpan window;

                    if (httpcontext.User.Identity.IsAuthenticated==true)
                    {
                        partitionkey = httpcontext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??  "anonymous";
                        limit = 70;
                        window = TimeSpan.FromSeconds(60);

                    }
                    else
                    {
                        partitionkey = httpcontext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                        limit = 40;
                        window = TimeSpan.FromSeconds(60);



                    }

                    
                    return RateLimitPartition.GetSlidingWindowLimiter<string>(partitionkey, factory =>
                    {

                        return new SlidingWindowRateLimiterOptions()
                        {

                            PermitLimit = limit,
                            SegmentsPerWindow = 6,
                            Window = window




                        };
                    });

                });


                configureOptions.OnRejected = async (context, CancellationToken) =>
                {

                    context.HttpContext.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;

                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                        context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
                    else
                        context.HttpContext.Response.Headers.RetryAfter = "60";
                    var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();




                    string IpAdress = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    string Id = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value?.ToString() ?? "anonymous";

                    logger.LogWarning("The users whose IP Adress:{Ipadress} or Id:{Id} exceed the rate limit", IpAdress, Id);

                    await context.HttpContext.Response.WriteAsync($"Rate Limit exceeded. Please try again ", CancellationToken);



                };


                configureOptions.AddPolicy("login", httpcontext =>
                {

                    string partionkey = httpcontext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                   return RateLimitPartition.GetSlidingWindowLimiter<string>(partionkey, factory =>
                    {


                        return new SlidingWindowRateLimiterOptions()
                        {

                            
                             PermitLimit=1,
                             SegmentsPerWindow = 10,
                             Window=TimeSpan.FromSeconds(60)
                             

                        };

                    });

                });
            });
        }
    }
}
