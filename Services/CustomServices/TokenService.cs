using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Services.DTO;
using Services.Exceptions;
using Services.Interfaces.ServiceInterface;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.Pkcs;
using System.Text;

namespace Services.CustomServices
{
    public class TokenService:ITokenService
    {

        private readonly IOptions<TokenInformation> TokenParameters;
        private readonly UserManager<UserProfile> userManager1;



        public TokenService(IOptions<TokenInformation> options,UserManager<UserProfile> userManager )
        {
            this.TokenParameters = options;
            this.userManager1 = userManager;
        }

        private SigningCredentials CreateSigningCredentials()
        {


            var symerkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TokenParameters.Value.Key));

            var signingCredential = new SigningCredentials(key: symerkey, SecurityAlgorithms.HmacSha256);

            return signingCredential;

        }

        public async Task<string> GenerateAuthenticationToken(string Id)
        {
            var signingcredentials= CreateSigningCredentials();
           
            var claimsIdentity=await  CreateClaimsIdentity(Id);

            DateTime expiredtime = DateTime.UtcNow.AddMinutes(TokenParameters.Value.Expiration.Minutes);

            var payload = new JwtPayload(issuer: TokenParameters.Value.Issuer, audience: TokenParameters.Value.Audience, claims: claimsIdentity.Claims, expires: expiredtime,notBefore:null);

            var header= new JwtHeader(signingcredentials);

            var jwtsecuritytoken = new JwtSecurityToken(header,payload);

            return new JwtSecurityTokenHandler().WriteToken(jwtsecuritytoken);



        }

        private async Task<ClaimsIdentity> CreateClaimsIdentity(string Id)
        {

            var Listofclaims = new List<Claim>();



            var user=await userManager1.FindByIdAsync(Id);

            if (user == null)
                throw new NotFoundUser();

            var claims=await userManager1.GetClaimsAsync(user);

            var roles = await userManager1.GetRolesAsync(user);

            var Idclaim = new Claim(ClaimTypes.NameIdentifier, Id);

            Listofclaims.Add(Idclaim);

           foreach (var claim in claims)
            {
                Listofclaims.Add(claim);
            }

            foreach (var claim in roles)
            {
                Listofclaims.Add(

                    new Claim(ClaimTypes.Role, claim)

                );
            }


            var claimsidentity = new ClaimsIdentity(Listofclaims);

            return claimsidentity;
        }




    }
}
