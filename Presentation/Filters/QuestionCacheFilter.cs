using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Services.DTO;
using System.Security.Claims;

namespace Presentaion.Filters
{
    public class QuestionCacheFilter : IResourceFilter
    {
        private readonly IMemoryCache _memoryCache;
        public QuestionCacheFilter(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {

        
        }



        public void OnResourceExecuting(ResourceExecutingContext context)
        {

            var memoryCache = context.HttpContext.RequestServices.GetRequiredService<IMemoryCache>();

            if (context.HttpContext.User == null)
                context.Result = new UnauthorizedResult();

            var IdClaim = context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);

            var idClaim = context.HttpContext.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (idClaim is null)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var challengestate = memoryCache.Get<ChallengeState>($"question_{IdClaim.Value}");


            if (challengestate is null)
            {
                context.Result = new NotFoundObjectResult("Any active question was not found");
                return;
            }


            if (DateTime.UtcNow > challengestate.ExpiredAt)
            {
                context.Result = new ObjectResult("Time was out")
                {
                    StatusCode = 408,
                };
            }
        }
    }
}
