using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfiguration
{
    internal class RefreshTokenSessionConfiguration : IEntityTypeConfiguration<RefreshTokenSession>
    {
        public void Configure(EntityTypeBuilder<RefreshTokenSession> builder)
        {

            builder.HasOne(x=>x.UserProfile).WithMany(x=>x.RefreshTokenSessions).HasForeignKey(x=>x.UserId);

          
        }

    }
}
