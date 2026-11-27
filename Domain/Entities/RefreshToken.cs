using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class RefreshToken
    {

        public Guid Id { get; set; }

        public string TokenHash { get; set; }

        public Guid SessionID { get; set; }

        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? RevokedAt { get; set; }

        public RefreshTokenSession RefreshTokenSession { get; set; }




    }
}
