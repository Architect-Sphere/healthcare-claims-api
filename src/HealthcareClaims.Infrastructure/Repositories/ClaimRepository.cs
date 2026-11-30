using HealthcareClaims.Application.Interfaces;
using HealthcareClaims.Domain.Entities;
using HealthcareClaims.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthcareClaims.Infrastructure.Repositories;

public class ClaimRepository : IClaimRepository
{
    private readonly ClaimsDbContext _context;

    public ClaimRepository(ClaimsDbContext context)
    {
        _context = context;
    }

    public async Task<Claim?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Claims
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<List<Claim>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Claims
            .AsNoTracking()
            .OrderByDescending(x => x.SubmittedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Claim claim,
        CancellationToken cancellationToken)
    {
        await _context.Claims.AddAsync(
            claim,
            cancellationToken);
    }

    public async Task AddClaimWithOutboxAsync(
        Claim claim,
        OutboxMessage outboxMessage,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await _context.Claims.AddAsync(
            claim,
            cancellationToken);

        await _context.OutboxMessages.AddAsync(
            outboxMessage,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}