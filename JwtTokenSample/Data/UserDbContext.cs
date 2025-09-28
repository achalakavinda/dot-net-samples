using JwtTokenSample.Enitities;
using Microsoft.EntityFrameworkCore;

namespace JwtTokenSample.Data
{
    public class UserDbContext (DbContextOptions<UserDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Lead> Leads => Set<Lead>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // USER
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // USER <-> CUSTOMER (optional 1–1, at most one Customer per User)
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne(u => u.Customer)
                .HasForeignKey<Customer>(c => c.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.UserId)
                .IsUnique()
                .HasFilter("[UserId] IS NOT NULL"); // allow many nulls, enforce uniqueness when set

            // USER <-> LEAD (optional 1–1, at most one Lead per User)
            modelBuilder.Entity<Lead>()
                .HasOne(l => l.User)
                .WithOne(u => u.Lead)
                .HasForeignKey<Lead>(l => l.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Lead>()
                .HasIndex(l => l.UserId)
                .IsUnique()
                .HasFilter("[UserId] IS NOT NULL");

            // LEAD <-> CUSTOMER (optional 1–1, customer converted from lead)
            // We place FK on Customer (Customer.LeafId). If set, it must be unique.
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Lead)
                .WithOne(l => l.Customer)
                .HasForeignKey<Customer>(c => c.LeadId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.LeadId)
                .IsUnique()
                .HasFilter("[LeadId] IS NOT NULL");

            base.OnModelCreating(modelBuilder);
        }

    }
}
