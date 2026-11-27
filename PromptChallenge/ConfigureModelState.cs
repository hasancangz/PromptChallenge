using Microsoft.AspNetCore.Mvc;
using Presentaion;

namespace PromptChallenge
{
    public static class ConfigureModelState
    {


        public static IMvcBuilder ModelStateConfigure(this IMvcBuilder mvcBuilder)
        {

           return mvcBuilder.ConfigureApiBehaviorOptions(setupAction =>
            {

                setupAction.InvalidModelStateResponseFactory = (actionContext =>
                {

                    var list = new List<ModelStateResponse>();

                    foreach (var key in actionContext.ModelState.Keys)
                    {

                        foreach (var error in actionContext.ModelState[key].Errors)
                        {
                            list.Add
                            (

                                    new ModelStateResponse()
                                    {
                                        Related = key,
                                        Message = error.Exception == null ? error.ErrorMessage : error.Exception.Message


                                        //errormessage sistem mesajı
                                    }
                            );
                        }


                    }

                    return new BadRequestObjectResult(list);



                });

            });

        }
    }
}
