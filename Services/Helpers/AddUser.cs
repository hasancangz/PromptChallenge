using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Services.DTO;
using Services.Exceptions;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Helpers
{
    public class AddUserHelper:IAddUser
    {

        private readonly UserManager<UserProfile> userManager;
        public AddUserHelper(UserManager<UserProfile> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<UserProfile> AddUser(UserTemplate userTemplate)
        {


            var userProfile = new UserProfile()
            {

                Email = userTemplate.Email,
                PasswordHash = userTemplate.PasswordHash,
                UserName = userTemplate.Username,
                EmailConfirmed = true,
                PhoneNumberConfirmed = false,
                AccessFailedCount = 0,
                LockoutEnabled = false,
                TwoFactorEnabled = false,
            };


            var identityresult = await userManager.CreateAsync(userProfile);

           

            if (!identityresult.Succeeded)
                throw new UserNotCreated();

         var user= await userManager.FindByNameAsync(userProfile.UserName);


            if (user is null)
                throw new NotFoundUser();

          return user;
          
        }
    }
}
