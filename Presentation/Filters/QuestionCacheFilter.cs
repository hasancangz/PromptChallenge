using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Services.DTO;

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


            
            var memoryCache = context.HttpContext.RequestServices.GetRequiredService<IMemoryCache>();

            context.HttpContext.Items.TryGetValue("User_Id", out object value);


            var challengestate=memoryCache.Get<ChallengeState>($"question_{value.ToString()}");


            if (challengestate is null)
                context.Result = new NotFoundObjectResult("Any active question was not found");
           
            if(DateTime.UtcNow > challengestate.ExpiredAt)
            {
                context.Result = new ObjectResult("Time was out")
                {
                    StatusCode=408,   
                };
            }
        }



        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            throw new NotImplementedException();
        }
    }
}
