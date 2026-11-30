using HealthcareClaims.Domain.Entities;

namespace HealthcareClaims.Application.Interfaces;

public interface IClaimRepository
{
    Task<Claim?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<List<Claim>> GetAllAsync(
        CancellationToken cancellationToken);

    Task AddAsync(
        Claim claim,
        CancellationToken cancellationToken);

    Task AddClaimWithOutboxAsync(
        Claim claim,
        OutboxMessage outboxMessage,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}