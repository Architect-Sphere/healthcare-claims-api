using HealthcareClaims.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthcareClaims.Infrastructure.Data;

public class ClaimsDbContext : DbContext
{
    public ClaimsDbContext(
        DbContextOptions<ClaimsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Claim> Claims => Set<Claim>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Claim>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.ClaimNumber)
                .IsUnique();

            entity.Property(x => x.ClaimNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.MemberId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.ProviderId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.ClaimAmount)
                .HasPrecision(18, 2);

            entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.EntityType)
                .HasMaxLength(100);

            entity.Property(x => x.Action)
                .HasMaxLength(100);

            entity.Property(x => x.PerformedBy)
                .HasMaxLength(100);
        });
    }
}