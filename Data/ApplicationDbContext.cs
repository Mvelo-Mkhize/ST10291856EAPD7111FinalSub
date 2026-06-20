using Microsoft.EntityFrameworkCore;
using ST10291856EAPD7111FinalSub.Models.Entities;

namespace ST10291856EAPD7111FinalSub.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<User> Users { get; set; }      

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
                entity.Property(u => u.Email).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Role).HasMaxLength(50).IsRequired();
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Client>()
                .HasMany(c => c.Contracts)
                .WithOne(c => c.Client)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Client>()
                .Property(c => c.CompanyName).HasMaxLength(100).IsRequired();

            modelBuilder.Entity<Client>()
                .Property(c => c.Email).HasMaxLength(100).IsRequired();

            modelBuilder.Entity<Client>()
                .Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<Contract>()
                .HasMany(c => c.ServiceRequests)
                .WithOne(s => s.Contract)
                .HasForeignKey(s => s.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contract>()
                .Property(c => c.ContractReference).HasMaxLength(50).IsRequired();

            modelBuilder.Entity<Contract>()
                .Property(c => c.ContractValue).HasPrecision(18, 2);

            modelBuilder.Entity<Contract>()
                .Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<Contract>()
                .HasIndex(c => c.ContractReference).IsUnique();

            modelBuilder.Entity<ServiceRequest>()
                .Property(s => s.Cost).HasPrecision(18, 2);

            modelBuilder.Entity<ServiceRequest>()
                .Property(s => s.CostInZAR).HasPrecision(18, 2);

            modelBuilder.Entity<ServiceRequest>()
                .Property(s => s.RequestDate).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}