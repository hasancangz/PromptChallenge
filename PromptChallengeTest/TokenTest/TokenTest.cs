using Domain.Entities;
using FluentAssertions.Extensions;
using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic.FileIO;
using Moq;
using Mscc.GenerativeAI.Types;
using Newtonsoft.Json.Converters;
using Services.CustomServices;
using Services.DTO;
using Services.Exceptions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Security.Claims;
using System.Text;
using static Azure.Core.HttpHeader;

namespace PromptChallengeTest.TokenTest
{
    public class TokenTest
    {

        private const string Issuer = "PromptChallenge.com";



        private const string Audience = "http://localhost:5006";
        private const string Key = "hfahfjsdngfsönuewhtqeştkjepwktjwepteşgmdlksmdls";

        private TimeSpan Expiration = TimeSpan.FromMinutes(15);




        private async Task CreateMoqClaimAndRole(Mock<IUserStore<UserProfile>> Iuserstore, UserProfile userprofile, string role)
        {

            Iuserstore.As<IUserClaimStore<UserProfile>>().Setup(expression => expression.GetClaimsAsync(userprofile, CancellationToken.None)).ReturnsAsync(new List<Claim>() { new Claim(ClaimTypes.NameIdentifier, userprofile.Id), new Claim(ClaimTypes.Name, userprofile.UserName) });


       


            Iuserstore.As<IUserRoleStore<UserProfile>>().Setup(expression => expression.GetRolesAsync(userprofile, CancellationToken.None)).ReturnsAsync(new List<string>() { role });

        }

        private Mock<IUserStore<UserProfile>> CreateMoqUserManager(UserProfile? userprofile)
        {

            var Iuserstore = new Mock<IUserStore<UserProfile>>();

            var userId = userprofile?.Id ?? "0";


            Iuserstore.Setup(expression => expression.FindByIdAsync(userId, CancellationToken.None)).ReturnsAsync(userprofile);

            return Iuserstore;


        }

        private UserManager<UserProfile> CreateUserManager(Mock<IUserStore<UserProfile>> Iuserstore)
        {

            var usermanager = new UserManager<UserProfile>(Iuserstore.Object, null, null, null, null, null, null, null, null);

            return usermanager;
        }



        public Mock<IOptions<TokenInformation>> CreateTokenOption()
        {
            var Ioption = new Mock<IOptions<TokenInformation>>();

            Ioption.Setup(option => option.Value.Key).Returns(Key);
            Ioption.Setup(option => option.Value.Audience).Returns(Audience);
            Ioption.Setup(option => option.Value.Issuer).Returns(Issuer);
            Ioption.Setup(option => option.Value.Expiration).Returns(Expiration);

            return Ioption;

        }

        public async Task<string?> CallingGenerateToken(UserManager<UserProfile> userManager, UserProfile? userProfile)
        { 
            var option = CreateTokenOption();

        var userProfileId = userProfile?.Id ?? "0";

            var tokenservice = new TokenService(option.Object, userManager);


            var token = await tokenservice.GenerateAuthenticationToken(userProfileId);

            return token;

        }


        [Fact]
        public async Task GenerateToken_ShouldThrowException_WhenUserNotFound()
        { 
            //0 koyunca null döndürecek findbyIdasync

            var usermoq = CreateMoqUserManager(null);
            var usermanager = CreateUserManager(usermoq);


            await Assert.ThrowsAsync<NotFoundUser>(async () =>
               {

                   await CallingGenerateToken(usermanager, null);

               });
        }


        private async Task<string> CreateFullStateOfToken(string Id_, string name, string role)
        {

            var userProfile = new UserProfile() { Id = Id_, UserName = name };

            var usermanager = CreateMoqUserManager(userProfile);

            await CreateMoqClaimAndRole(usermanager, userProfile, role);

            var literalusermanager = CreateUserManager(usermanager);

            var token = await CallingGenerateToken(literalusermanager, userProfile);

            return token;
        }
        
        [Theory]
        [InlineData("10", "hasancan", "admin")]
        [InlineData("20", "ahmet", "user")]
        public async Task IsTokenEmpty(string Id_,string name,string role)
        {
            string token = await CreateFullStateOfToken(Id_, name, role);

            Assert.NotNull(token);
            Assert.NotEmpty(token);

        }

        [Theory]
        [InlineData("10", "hasancan", "admin")]
        public async Task CanReadToken(string Id_,string name,string role)
        {
            string token = await CreateFullStateOfToken(Id_, name, role);


            var jwtsecurityhandler = new JwtSecurityTokenHandler();
       
           

            var CanReadToken = jwtsecurityhandler.CanReadToken(token);
           
            Assert.True(CanReadToken);
        }

        [Theory]
        [InlineData("10", "hasancan", "admin")]
        public async Task ValidateNameIdentifierValue(string Id_,string name,string role)
        {
            string token = await CreateFullStateOfToken(Id_, name, role);

             var jwttoken = GenerateJwtSecurityToken(token);

            var nameidentit = jwttoken.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).Any(claim => claim.Value == Id_);

            Assert.True(nameidentit);
            
        }

        private JwtSecurityToken GenerateJwtSecurityToken(string token)
        {

            var jwtsecurityhandler = new JwtSecurityTokenHandler();


            var jwttoken = jwtsecurityhandler.ReadJwtToken(token);

            

            return jwttoken;

        }

        [Theory]
        [InlineData("10", "hasancan", "admin")]
        public async Task ValidateNameValue(string Id_,string name_,string role)
        {
            string token = await CreateFullStateOfToken(Id_, name_, role);

            var jwttoken = GenerateJwtSecurityToken(token);

                        var Boolname = jwttoken.Claims.Any(x => x.Type == ClaimTypes.Name && x.Value == name_);

            Assert.True(Boolname);
            
        }
        [Theory]
        [InlineData("10", "hasancan", "admin")]
        public async Task ValidateRoleValue(string Id_,string _name,string role)
        {
            string token = await CreateFullStateOfToken(Id_, _name, role);


            var jwttoken = GenerateJwtSecurityToken(token);

          

            var Boolrole = jwttoken.Claims.Any(x => x.Type == ClaimTypes.Role && x.Value == role);

            Assert.True(Boolrole);
            
        }

        [Theory]
        [InlineData("10", "hasancan", "admin")]
        public async Task ValidateExpiredValue(string Id_,string _name,string role)
        {

            var beforeTokenCreation = DateTimeOffset.UtcNow;

            string token = await CreateFullStateOfToken(Id_, _name, role);


            var jwttoken = GenerateJwtSecurityToken(token);

            var expiredtime = jwttoken.ValidTo;

            var expectedExpiration = beforeTokenCreation.AddMinutes(15).UtcDateTime;

            var timeDifference = Math.Abs((expiredtime - expectedExpiration).TotalSeconds);

            Assert.True(timeDifference < 2,
                $"Expiration süresi beklenenden farklı. Beklenen: {expectedExpiration}, Gerçek: {expiredtime}");
        }

        [Theory]
        [InlineData("10", "hasancan", "admin")]
        public async Task ValidateToken_ShouldReturnPrincipal_WhenTokenIsValid(string Id_,string _name,string role)
        {

            

            var TokenValidationParameters = new TokenValidationParameters()
            {

                ValidateLifetime = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,


                ValidAudience = Audience,
                ValidIssuer = Issuer,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key))

            };

            var token = await CreateFullStateOfToken(Id_, _name, role);

            var validtoken = new JwtSecurityTokenHandler().ValidateToken(token, TokenValidationParameters, out SecurityToken validatedToken);


            Assert.NotNull(validatedToken);

            




        }



    }
}
