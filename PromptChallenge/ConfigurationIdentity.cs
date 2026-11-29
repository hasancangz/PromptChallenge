using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Persistence.Context;
namespace PromptChallenge
{
    public static class ConfigurationIdentity
    {


        public static void ConfigureIdentity(this WebApplicationBuilder webApplicationBuilder)
        {


            webApplicationBuilder.Services.AddIdentityCore<UserProfile>(setupAction =>
            {


                setupAction.Password = new PasswordOptions()
                {
                    RequireDigit = true,
                    RequiredLength = 8,
                    RequiredUniqueChars = 1,
                    RequireLowercase = false,
                    RequireUppercase = true
                };

                setupAction.Lockout = new LockoutOptions()
                {

                    DefaultLockoutTimeSpan = TimeSpan.FromMinutes(6),
                    MaxFailedAccessAttempts = 4,
                    AllowedForNewUsers = true
                };

                setupAction.User = new UserOptions()
                {
                    RequireUniqueEmail = true,
                    AllowedUserNameCharacters =
    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789çğıöşüÇĞİÖŞÜ._-"
                };

            
            }).AddDefaultTokenProviders().AddRoles<IdentityRole>().AddRoleManager<RoleManager<IdentityRole>>().AddEntityFrameworkStores<DbContextPR>();
        }
    }
}
