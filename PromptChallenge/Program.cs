using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Persistence.Interfaces;
using Persistence.Repository;
using Presentaion;
using Presentaion.Controller;
using PromptChallenge;
using Serilog;
using Services.AI;
using Services.CustomServices;
using Services.FluentValidation;
using Services.Interfaces;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using System.Text.Json.Serialization;
using Services.DTO;
using Services.Interfaces.ServiceInterface;
using Persistence.Context;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Persistence.Transaction.Interface;
using Persistence.Transaction;
using Services.ExternalProvider;
using Services.Helpers;






var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddControllers().ModelStateConfigure().AddApplicationPart(typeof(GameController).Assembly).AddJsonOptions(configure=>configure.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();



builder.DbConfiguration();

builder.SeriLogConfiguration();

builder.Services.Configure<TokenInformation>(builder.Configuration.GetSection("TokenParameters"));

builder.Services.Configure<EmailDto>(builder.Configuration.GetSection("EmailSettings"));

builder.AddGemini(builder.Configuration);

builder.Services.AddMemoryCache();

builder.Services.AddEndpointsApiExplorer();

builder.Services.Configure<Aud>(builder.Configuration);

builder.ConfigureOutResponseCaching()
    ;
builder.Services.AddScoped<IGameHistory,GameHistoryService>();

builder.Services.AddAutoMapper(x=>x.AddProfile<MappingProfile>());
builder.Services.AddScoped<IEvaluvatedPromptRepository,EvaluvatedRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<IGameService,GameService>();

builder.ConfigureRateLimit();


builder.Services.Configure<UrlInfo>(builder.Configuration.GetSection("AppUrl"));

builder.ConfigureAuthentication();

builder.ConfigureIdentity();

builder.Services.AddScoped<IRegisterService, RegisterService>();

builder.Services.AddTransient<IBeginTransaction,EFBeginTransaction>();

builder.Services.AddScoped<IPendingRegistrationRepository, PendingRegistrationRepository>();

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<IRefreshTokenService,RefreshTokenService>();

builder.Services.AddScoped<IExternalProvider, GoogleProvider>();

builder.Services.AddScoped<ITokenService,TokenService>();

builder.Services.AddScoped<IExternalService,ExternalRegisterService>();

builder.Services.AddScoped<IAddUser, AddUserHelper>();


builder.Services.AddScoped<IRefreshTokenRepository,RefreshTokenRepository>();


builder.Services.AddScoped<VerifyEmailRequest>();

builder.Services.AddScoped<ILoginService, LoginService>();

builder.Services.AddScoped(typeof(SessionRepository));

builder.Services.AddValidatorsFromAssembly(typeof(ChallengeResponseValidator).Assembly);

builder.Services.AddScoped<IUserInformation, UserInformationService>();

builder.Services.AddFluentValidationAutoValidation();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    //using var scope = app.Services.CreateScope();
    //var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserProfile>>();

    //var userprofile = new UserProfile()
    //{
    //    PhoneNumberConfirmed = true,
    //    TwoFactorEnabled = true,
    //    LockoutEnabled = true,
    //    AccessFailedCount = 0,
    //    UserName = "Hasancan888",
    //    EmailConfirmed = true,
    //    Email="fölpsmfdsljfn@gmail.com"
    //};

    //if (await userManager.FindByNameAsync(userprofile.UserName) == null)
    //{
    //    var result = await userManager.CreateAsync(userprofile, "Hasnacan78745!");

       
    //}
}

//map controller
app.UseHttpsRedirection();

app.UseSerilogRequestLogging();


app.UseRouting();

var logger = app.Services.GetRequiredService<ILogger<Program>>();

app.ConfigureGlobalExceptionHandler(logger);

app.UseAuthentication();

app.UseAuthorization();

app.UseRateLimiter();



app.UseOutputCache();

app.MapControllers(); 

//app.UseMiddleware<AddIdtoItemsMiddleware>(); // ✅ Sonra middleware

app.Run();