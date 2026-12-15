using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Services.DTO;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Buffers.Text;
using System.ComponentModel;

namespace PromptChallenge
{
    public static class ConfigurationAuthentication
    {


        public static void ConfigureAuthentication(this WebApplicationBuilder webApplicationBuilder)
        {

            webApplicationBuilder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, option =>
            {
                option.Events = new JwtBearerEvents
                {
                    OnMessageReceived = ctx =>
                    {
                        Console.WriteLine("AUTH HEADER: " + ctx.Request.Headers.Authorization);
                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = ctx =>
                    {
                        Console.WriteLine("FAILED: " + ctx.Exception.Message);
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = ctx =>
                    {
                        Console.WriteLine("VALIDATED: " + ctx.Principal?.Identity?.Name);
                        return Task.CompletedTask;
                    }
                };


                var tokenSection = webApplicationBuilder.Configuration.GetSection("TokenParameters");


                var TokenParameters=tokenSection.Get<TokenInformation>();

                option.TokenValidationParameters = new TokenValidationParameters()
                {

                    ValidateLifetime = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,


                    ValidAudience = TokenParameters.Audience,
                    ValidIssuer = TokenParameters.Issuer,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TokenParameters.Key))

                };




            });

        }
    }
}
