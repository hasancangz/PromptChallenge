using Microsoft.IdentityModel.Tokens;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Services.Helpers
{
    internal static class GenerateEmailToken
    {

        internal static string CreateEmailToken()
        {

            var bytesform = RandomNumberGenerator.GetBytes(32);

            var base64form = Base64UrlEncoder.Encode(bytesform);

            return base64form;

        }

        internal static string Hashing(string emailtoken)
        {

            var decode=Base64Url.DecodeFromChars(emailtoken);

            var sha256 = SHA256.HashData(decode);

            var base64form = Base64UrlEncoder.Encode(sha256);

            return base64form;

        }
    }
}
