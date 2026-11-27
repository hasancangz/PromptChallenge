using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Services.Exceptions
{
    internal class LeaderboardException : ClientException
    {
        public LeaderboardException(string? message) : base(message)
        {
        }

    }
}
