using DataModel.Entities;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppIdentityDbContext : IdentityDbContext<AppUser>, IDataProtectionKeyContext
    {
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "1",
                    Name = "Administrator",
                    NormalizedName = "ADMINISTRATOR"
                },
                new IdentityRole
                {
                    Id = "2",
                    Name = "Creator",
                    NormalizedName = "CREATOR"
                },
                new IdentityRole
                {
                    Id = "3",
                    Name = "Responder",
                    NormalizedName = "RESPONDER"
                }
            );

            modelBuilder.Entity<DataProtectionKey>(b =>
            {
                b.ToTable("DataProtectionKeys");
                b.Property(x => x.FriendlyName).HasMaxLength(256);
            });
        }
    }
}
