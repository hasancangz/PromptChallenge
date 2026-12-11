using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using Services.CustomServices;
using Services.DTO;
using Services.Interfaces;
using Services.Interfaces.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controller
{


    [ApiController]
    [Route("[controller]")]
    public class VerificationController:ControllerBase
    {

        private readonly VerifyEmailRequest verificationService1;

        private readonly  IAddUser addUser;

        private readonly ILoginService loginService;

        public VerificationController(VerifyEmailRequest verificationService,IAddUser addUser,ILoginService loginService)
        {
            this.verificationService1 = verificationService;
            this.addUser = addUser;
            this.loginService = loginService;
        }

        [HttpPost("verify")]
        public async Task<AuthenticationTokenDto> VerifyEmail([FromBody] VerificationTokenDto  verificationTokenDto)
        {



            var usertemplate=await verificationService1.VerifyToken(verificationTokenDto);

            var user=await addUser.AddUser(usertemplate);

            var tokendto = await loginService.LoginAsync(user.Id);

            return tokendto;

        }


        
    }
}
