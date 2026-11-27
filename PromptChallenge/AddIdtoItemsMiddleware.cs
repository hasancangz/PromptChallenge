//using System.Security.Claims;

//namespace PromptChallenge
//{
//    public class AddIdtoItemsMiddleware
//    {

//        private readonly RequestDelegate _next;

//        public AddIdtoItemsMiddleware(RequestDelegate requestDelegate)
//        {
//            _next = requestDelegate;
//        }

//        public async Task InvokeAsync(HttpContext context)
//        {

//            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier).Value;

//            if(userId !=null)
//                context.Items.Add("User_Id",userId);
            


//            await _next(context); 
//        }
//    }
//}
