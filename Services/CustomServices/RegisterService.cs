using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CustomServices
{
    public class PasswordRegisterService
    {

        //ilk olarak username ve password istenecek
        //fluentvalidatiob bindingten sonra değerleri uygunluğa göre kontrol eder.
        //gelen değerler uygunsa username unique kontrolü yapılır.
        //geçerliyse kişi kaydedilir ve ana menüye atılıp giriş yapılması istenir.

        private UserManager<UserProfile> userManager;

        public PasswordRegisterService(UserManager<UserProfile> userManager)
        { 
            this.userManager = userManager;
        }
    
    
        public async Task Register(PasswordRegisterDto registerDto)
        {

            var user = await userManager.FindByNameAsync(registerDto.Username);

            if (user is not null)
                throw new Exception();


            var newuser = new UserProfile()
            {
                UserName= registerDto.Username,
                
            };

            
            var Createduser = await userManager.CreateAsync(newuser, registerDto.Password);

        }

    }
}
