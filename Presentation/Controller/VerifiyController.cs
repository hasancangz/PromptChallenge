using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using Services.CustomServices;
using Services.DTO;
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

        private readonly  IRegisterService registerService;

        public VerificationController(VerifyEmailRequest verificationService,IRegisterService registerService)
        {
            this.verificationService1 = verificationService;
            this.registerService = registerService;
        }

        [HttpPost("verify")]
        public async Task sdfs([FromBody] VerificationTokenDto  verificationTokenDto)
        {



            var usertemplate=await verificationService1.VerifyToken(verificationTokenDto);

            await registerService.AddVerifiedUser(usertemplate);



        }


        
    }
}
