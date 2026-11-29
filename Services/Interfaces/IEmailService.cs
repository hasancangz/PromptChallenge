using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IEmailService
    {
        public Task SendVerificationEmailAsync(
        string recipientEmail,
        string token);

      

    };
    
}   





