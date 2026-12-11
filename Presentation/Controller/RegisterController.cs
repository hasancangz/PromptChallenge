using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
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
    public class RegisterController : ControllerBase
    {

        private readonly IRegisterService registerService;

        private readonly IExternalService externalService;

        private readonly ILoginService loginService;


        public RegisterController(IRegisterService registerService,IExternalService externalService,ILoginService loginService)
        {

            this.registerService = registerService;
            this.externalService = externalService;
            this.loginService = loginService;
        }


        [HttpPost("register")]
        public async Task Register([FromBody] PendingRegistrationDto pendingRegistrationDto)
        {

           await registerService.RegisterProcess(pendingRegistrationDto);


        }

        [HttpPost("ExternalRegister")]
        public async Task<AuthenticationTokenDto> ExternalRegister([FromBody] string credential)
         {

            var Id=await externalService.RegisterThroughProvider(credential);

            var tokendto = await loginService.LoginAsync(Id);

            return tokendto;


        }
    }
}
