using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Converter;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfiguration
{
    public class EvaluvatedPromptConfiguration : IEntityTypeConfiguration<EvaluvatedPrompt>
    {
        public void Configure(EntityTypeBuilder<EvaluvatedPrompt> builder)
        {

           


            builder.Property(x => x.ChallengeCategory).HasConversion(new ConverterEnumtoString<ChallengeCategory>());

            builder.Ignore(x=>x.ElapsedMs);

                


        }
    }
}
