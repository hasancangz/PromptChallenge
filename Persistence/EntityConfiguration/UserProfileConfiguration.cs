using Domain.Entities;
using Domain.TechnologiesEnums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client.NativeInterop;
using Persistence.Converter;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Persistence.EntityConfiguration
{
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {



            builder.HasMany(user => user.EvaluvatedPrompts).WithOne(x => x.UserProfile)
                .HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.UserName);

            builder.ComplexProperty(user => user.ChosenTechnologies, buildAction =>
            {

                buildAction.Property(x=>x.ORMTechnology).HasConversion(new ConverterEnumtoString<ORMTechnologies>()).HasDefaultValue(ORMTechnologies.EF).HasColumnName("ORM");

                buildAction.Property(x => x.BackendTechonolgy).HasConversion(new ConverterEnumtoString<BackendFramework>()).HasDefaultValue(BackendFramework.AspNetCore).HasColumnName("Backend");


                buildAction.Property(x => x.ProgramingTechnology).HasConversion(new ConverterEnumtoString<ProgrammingLanguages>()).HasDefaultValue(ProgrammingLanguages.CSharp).HasColumnName("ProgrammingLanguage");


                buildAction.Property(x => x.SQLTechnology).HasConversion(new ConverterEnumtoString<SqlTechnologies>()).HasDefaultValue(SqlTechnologies.MsSQL).HasColumnName("SQL");


               


            });


        }
    }
}
