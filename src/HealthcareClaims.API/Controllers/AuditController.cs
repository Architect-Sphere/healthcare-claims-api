using HealthcareClaims.Domain.Constants;
using HealthcareClaims.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthcareClaims.API.Controllers;

[ApiController]
[Route("api/audit")]
[Authorize(Policy = "CanReviewClaims")]
public class AuditController : ControllerBase
{
    private readonly ClaimsDbContext _context;

    public AuditController(ClaimsDbContext context)
    {
        _context = context;
    }

    [HttpGet("{claimId:guid}")]
    public async Task<IActionResult> GetClaimHistory(
        Guid claimId,
        CancellationToken cancellationToken)
    {
        var history = await _context.AuditLogs
            .AsNoTracking()
            .Where(x =>
                x.EntityId == claimId &&
                x.EntityType == "Claim")
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                x.Id,
                x.EntityId,
                x.Action,
                x.PerformedBy,
                x.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Ok(history);
    }
}