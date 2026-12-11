using Microsoft.Extensions.Options;
using Services.DTO;
using Services.Interfaces.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Text;
using Google.Apis.Auth;
using Services.Helpers;


namespace Services.ExternalProvider
{
    public class GoogleProvider : IExternalProvider
    {

        private readonly IOptions<Aud> options1;

        public GoogleProvider(IOptions<Aud> options)
        {
            this.options1 = options;
        }

        public async Task<ExternalProviderDto> GetUserInfoFromProvider(string IdToken)
        {


            var validationSettings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new List<string>() { options1.Value.ClientId }
            };


            var validateToken = await GoogleJsonWebSignature.ValidateAsync(IdToken, validationSettings);

            if (validateToken is null)
                throw new Exception("");


            if (!validateToken.EmailVerified && string.IsNullOrEmpty(validateToken.Email))
                    throw new Exception();


            return new ExternalProviderDto()
            {
                EmailVerified = validateToken.EmailVerified,
                ProviderEmail=validateToken.Email,
                ProviderKey=validateToken.Subject,
                ProviderName=ProviderName.Google.ToString()
            };

        }
    }
}
