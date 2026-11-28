using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class PendingRegistration
    {

        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public Guid Id { get; set; }
        public DateTime ExpiredTime { get; set; }

    }
}
