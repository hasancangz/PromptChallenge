using Microsoft.AspNetCore.Mvc;
using Services.CustomServices;
using System;
using System.Collections.Generic;
using System.Text;
using Services.Interfaces;
using Services.DTO;
using Microsoft.Extensions.Primitives;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Services.Exceptions;

namespace Presentaion.Controller
{


    [ApiController]
    [Route("[controller]")]
    public class AuthenticationController:ControllerBase
    {

        private readonly ILoginService loginService;

        public AuthenticationController(ILoginService loginService)
        {
                    
            this.loginService = loginService;
        }


        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDto loginDto)
        {

            var TokenDto = await loginService.LoginAsync(loginDto.Username, loginDto.Password);


            var cookieoption = new CookieOptions()
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                SameSite = SameSiteMode.Strict,
            };


            HttpContext.Response.Cookies.Append("RefreshToken", TokenDto.RefreshToken,cookieoption);

            HttpContext.Response.Cookies.Append("SessionId",TokenDto.SessionId.ToString(),cookieoption);

           

            return Ok(TokenDto.AuthenticationToken);
        }

        [HttpPost("refresh")]

        public async Task<IActionResult> RefreshAsync()
        {

            var refreshToken = HttpContext.Request.Cookies["RefreshToken"];

            if (refreshToken == null)
                throw new NotFoundRefreshTokenException();

            var stringSessionId = HttpContext.Request.Cookies["SessionId"];


            if (!Guid.TryParse(stringSessionId, out Guid sessionId))
                throw new FormatException();


            var refreshProcessDto = await loginService.RefreshTokenAsync(refreshToken, sessionId);

            var cookieoption = new CookieOptions()
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                SameSite = SameSiteMode.Strict,
            };


            HttpContext.Response.Cookies.Append("RefreshToken", refreshProcessDto.RefreshToken, cookieoption);

            HttpContext.Response.Cookies.Append("SessionId", refreshProcessDto.SessionId.ToString(), cookieoption);

            return Ok(refreshProcessDto.AuthenticationToken);

        }


    }
}
