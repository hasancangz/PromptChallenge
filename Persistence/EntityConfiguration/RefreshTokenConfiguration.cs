using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfiguration
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {


            builder.HasOne(x => x.RefreshTokenSession).WithMany(x=>x.RefreshTokens).HasForeignKey(x => x.SessionID).OnDelete(DeleteBehavior.Cascade);



        }
    }
}
