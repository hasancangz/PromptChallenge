using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfiguration
{
    public class EvaluvatedPromptConfiguration : IEntityTypeConfiguration<EvaluvatedPrompt>
    {
        public void Configure(EntityTypeBuilder<EvaluvatedPrompt> builder)
        {

           


            builder.Property(x => x.ChallengeCategory).HasConversion(c => c.ToString(), strg => Enum.Parse<ChallengeCategory>(strg));

            builder.Ignore(x=>x.ElapsedMs);

                


        }
    }
}
