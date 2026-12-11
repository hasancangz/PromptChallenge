using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Persistence.Repository;
using Persistence.Transaction.Interface;
using Services.DTO;
using Services.Exceptions;
using Services.Interfaces;
using Services.Interfaces.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CustomServices
{
    public class ExternalRegisterService:IExternalService
    {

        private readonly IExternalProvider externalProvider1;

        private readonly UserManager<UserProfile> userManager;

        private const string TemplateUserName="user";

        private readonly IAddUser addUser1;

        private readonly UserRepository userRepository1;

        private IBeginTransaction beginTransaction1;

        private ITokenService tokenService;

        

        public ExternalRegisterService(IExternalProvider externalProvider,UserManager<UserProfile> userManager,UserRepository userRepository,IAddUser addUser,IBeginTransaction beginTransaction)
        {
            this.externalProvider1 = externalProvider;
            this.userManager=userManager;
            this.addUser1 = addUser;
            this.beginTransaction1 = beginTransaction;
            this.userRepository1=userRepository;
        }

        public async Task<string> RegisterThroughProvider( string credential)
        {

            var externalProviderDto = await externalProvider1.GetUserInfoFromProvider(credential);

            var DoesEmailExists = await userRepository1.CheckEmail(externalProviderDto.ProviderEmail);

            var transaction = await beginTransaction1.BeginTransaction();

            try
            {
                if (!DoesEmailExists)
                {

                    await EmailExists(externalProviderDto.ProviderEmail);
                }


                var externaluser = await userManager.FindByLoginAsync(externalProviderDto.ProviderName, externalProviderDto.ProviderKey);

                if (externaluser is not null)
                    return externaluser.Id;


                var identityresult = await AddUserToLoginTable(externalProviderDto);

                if (!identityresult.Succeeded)
                        throw new UserNotCreated();


                var registerexternaluser = await userManager.FindByLoginAsync(externalProviderDto.ProviderName, externalProviderDto.ProviderKey);


                return registerexternaluser.Id;

            }
            catch
            {

               await transaction.RollBack();
               throw;

            }
            finally
            {

                await transaction.Commit();
            
            }

        }

        private async Task EmailExists(string email)
        {

            var stringbuilder = new StringBuilder(TemplateUserName);
            var guid = Guid.NewGuid().ToString("N").Substring(0, 8);

            var username = stringbuilder.Append(guid).ToString();

            var usertemplate = new UserTemplate()
            {
                Email = email,
                PasswordHash = null,
                Username = username
            };

            await addUser1.AddUser(usertemplate);
        }

        private async Task<IdentityResult> AddUserToLoginTable(ExternalProviderDto externalProviderDto)
        {

            var user = await userManager.FindByEmailAsync(externalProviderDto.ProviderEmail);

            var userlogininfo = new UserLoginInfo(loginProvider: externalProviderDto.ProviderName, providerKey: externalProviderDto.ProviderKey, providerDisplayName: externalProviderDto.ProviderName);

            var identityresult = await userManager.AddLoginAsync(user, userlogininfo);

            return identityresult;
        }
    }
}
