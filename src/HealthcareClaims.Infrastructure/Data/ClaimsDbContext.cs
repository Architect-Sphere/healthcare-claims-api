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
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();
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
        modelBuilder.Entity<AppUser>(entity =>
{
    entity.HasKey(x => x.Id);

    entity.HasIndex(x => x.Username)
        .IsUnique();

    entity.HasIndex(x => x.Email)
        .IsUnique();

    entity.Property(x => x.Username)
        .HasMaxLength(100)
        .IsRequired();

    entity.Property(x => x.Email)
        .HasMaxLength(200)
        .IsRequired();

    entity.Property(x => x.PasswordHash)
        .IsRequired();

    entity.Property(x => x.Role)
        .HasMaxLength(50)
        .IsRequired();
});
        modelBuilder.Entity<OutboxMessage>(entity =>
{
    entity.HasKey(x => x.Id);

    entity.Property(x => x.EventType)
        .HasMaxLength(150)
        .IsRequired();

    entity.Property(x => x.Topic)
        .HasMaxLength(150)
        .IsRequired();

    entity.Property(x => x.Payload)
        .IsRequired();

    entity.HasIndex(x => new
    {
        x.PublishedAtUtc,
        x.OccurredAtUtc
    });
});
        modelBuilder.Entity<ProcessedEvent>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.EventType)
                .HasMaxLength(150)
                .IsRequired();
        });
    }
}