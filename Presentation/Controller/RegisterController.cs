using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Services.DTO;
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


        public RegisterController(IRegisterService registerService)
        {

            this.registerService = registerService;
        }


        [HttpPost("register")]
        public async Task Register([FromBody] PendingRegistrationDto pendingRegistrationDto)
        {

           await registerService.RegisterProcess(pendingRegistrationDto);

        }
    }
}
