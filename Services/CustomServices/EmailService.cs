using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MimeKit;
using Services.DTO;
using Services.Interfaces;

namespace Services.CustomServices
{ 

    public class EmailService:IEmailService
    {

        private IOptions<EmailDto> emaildto;
        public EmailService(IOptions<EmailDto> emaildto)
        {
            this.emaildto = emaildto;

        }

        public async Task SendVerificationEmailAsync( string recipientEmail,string link)
        {

       
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(
               emaildto.Value.FromName,
               emaildto.Value.FromEmail
            ));

            message.To.Add(MailboxAddress.Parse(recipientEmail));
            message.Subject = "E-posta doğrulama kodunuz";

            message.Body = new TextPart("html")
            {
                Text = $@"
            <h2>Email Confirm</h2>
            <p>Click below button to confirm your account:</p>
            <p><a href=""{link}"">Confirm Email</a></p>
            <p>Paste this address to browser if the button wouldn't work:<br>{link}</p>
            <p>Dont Share this connection to anyone !!</p>"
            };
            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
               emaildto.Value.Host,
                emaildto.Value.Port,
                SecureSocketOptions.StartTls
            );

            await smtp.AuthenticateAsync(
                 emaildto.Value.FromEmail,
                emaildto.Value.Password
            );

            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }

  
}