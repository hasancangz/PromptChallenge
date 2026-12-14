using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Persistence.Interfaces;
using Persistence.Repository;
using Services.DTO;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Helpers
{
    internal  static class SendEmailForConfirm
    {


        internal  static async Task SendTokenToUser(VerificationTokenDto verificationTokenDto, IEmailService emailService1, IOptions<UrlInfo> UrlInfo)
        {

             var link = $"{UrlInfo.Value.BaseUrl}/verify?token={Uri.EscapeDataString(verificationTokenDto.Token)}&email={Uri.EscapeDataString(verificationTokenDto.Email)}";

            await emailService1.SendVerificationEmailAsync(verificationTokenDto.Email, link);


        }

    }
}
