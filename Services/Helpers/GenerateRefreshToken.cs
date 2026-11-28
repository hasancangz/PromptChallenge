using Microsoft.IdentityModel.Tokens;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Services.Helpers
{
    internal static class GenerateRefreshToken
    {

        internal static string CreateRefreshToken()
        {

            var bytesform = RandomNumberGenerator.GetBytes(32);

            var base64form = Base64UrlEncoder.Encode(bytesform);

            return base64form;

        }

        internal static string HashingRefreshToken(string refreshtoken)
        {
            var bytes = Base64Url.DecodeFromChars(refreshtoken);

            var sha256 = SHA256.HashData(bytes);

            var hashtobase64 = Base64UrlEncoder.Encode(sha256);

            return hashtobase64;

        }
    }
}
