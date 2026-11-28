using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Persistence.Context
{
    public class DbContextPR:IdentityDbContext<UserProfile>
    {
        public DbContextPR(DbContextOptions options) : base(options)
        {
        }


        public DbSet<EvaluvatedPrompt> EvaluvatedPrompts { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<RefreshTokenSession> RefreshTokenSessions { get; set; }

        public DbSet<PendingRegistration> PendingRegistrations { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {


           base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }


    }
}
