using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Ecommerce.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Ecommerce.Models.Auth;

namespace Ecommerce.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser> 

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.NormalizedEmail)
                .HasDatabaseName("EmailIndex")
                .IsUnique();
        }
    }
}
