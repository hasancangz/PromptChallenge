using Microsoft.AspNetCore.Mvc;
using Persistence.Repository;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentaion.Controller
{


    [ApiController]
    [Route("[controller]")]
    public class UserInformationController:ControllerBase
    {


        private readonly IUserInformation userInformation1;

        public UserInformationController(IUserInformation userInformation)
        {
            this.userInformation1 = userInformation;
        }


        [HttpGet("profileInformation/{Id}")]
        public async Task<IActionResult>ProfileInformation([FromRoute]string Id)
        {


            var profileinformation = await userInformation1.GetProfile(Id);

            return Ok(profileinformation);
        }

    }
}
