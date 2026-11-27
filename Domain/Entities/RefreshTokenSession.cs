using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class RefreshTokenSession
    {

        public Guid Id { get; set; }

        public string UserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime LastActiveAt { get; set; }

        public UserProfile UserProfile { get; set; }

        public IEnumerable<RefreshToken> RefreshTokens { get; set; }=new List<RefreshToken>();

    }
}
