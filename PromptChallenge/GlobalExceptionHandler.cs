using Json.More;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services.Exceptions;
using System.Net;
using System.Security.Claims;
using System.Text.Json;

namespace PromptChallenge
{
    public static class GlobalExceptionHandler
    {

        
        public static void ConfigureGlobalExceptionHandler(this WebApplication webApplication,ILogger<Program> logger)
        {


            webApplication.UseExceptionHandler(options =>
            {


                options.Run(async httpcontext =>
                {

                    var UserId = httpcontext.User.FindFirst(ClaimTypes.NameIdentifier);

                    var templateofmessage = "TraceIdentifer:{traceidentity} -UserId:{userıd}-ErrorMessage:{errormessage} - Path:{path}";

                    httpcontext.Response.Headers.Add("Trace_Identifer", httpcontext.TraceIdentifier);


                    var exceptionHandlerFeature=httpcontext.Features.Get<IExceptionHandlerFeature>();

                   if(exceptionHandlerFeature.Error is AppException appException)
                    {

                        httpcontext.Response.StatusCode = (int)appException.HttpStatusCode;

                        logger.Log(appException.LogLevel,templateofmessage,httpcontext.TraceIdentifier,UserId,exceptionHandlerFeature.Error.Message,httpcontext.Request.Path);

                    }
                    else
                    {

                        httpcontext.Response.StatusCode=(int)HttpStatusCode.InternalServerError;

                        logger.LogError(templateofmessage, httpcontext.TraceIdentifier, UserId, exceptionHandlerFeature.Error.Message, httpcontext.Request.Path);

                    }


                    var problem = new
                    {

                        Status = httpcontext.Response.StatusCode,
                        TraceIdentity = httpcontext.TraceIdentifier,
                        ErrorMessage = exceptionHandlerFeature.Error.Message

                    };


                    await httpcontext.Response.WriteAsJsonAsync(problem);

                });


            });
           
        }

    }
}
