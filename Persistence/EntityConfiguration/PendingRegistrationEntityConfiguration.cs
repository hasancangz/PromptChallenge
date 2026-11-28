using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfiguration
{
    public class PendingRegistrationEntityConfiguration : IEntityTypeConfiguration<PendingRegistration>
    {
        public void Configure(EntityTypeBuilder<PendingRegistration> builder)
        {

            builder.HasKey(x=>x.Id);


            //IsUnique
            builder.HasIndex(x => x.Username).IsUnique();

            builder.HasIndex(x=>x.Email).IsUnique();

            builder.HasIndex(x=>x.Token).IsUnique();

           


            //IsRequired
            builder.Property(x => x.Username).IsRequired(true).HasMaxLength(30);

            builder.Property(x => x.Email).IsRequired(true).HasMaxLength(256);

            builder.Property(x => x.PasswordHash).IsRequired(true);

            builder.Property(x => x.Token).IsRequired(true).HasMaxLength(64);


            builder.Property(x => x.ExpiredTime).IsRequired(true);


        }
    }
}
