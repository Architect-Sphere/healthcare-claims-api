using HealthcareClaims.Application.DTOs;
using HealthcareClaims.Domain.Constants;
using HealthcareClaims.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareClaims.API.Controllers;

[ApiController]
[Route("api/claims-review")]
[Authorize(Policy = "CanReviewClaims")]
public class ClaimsReviewController : ControllerBase
{
    private readonly ClaimsWorkflowService _workflow;

    public ClaimsReviewController(
        ClaimsWorkflowService workflow)
    {
        _workflow = workflow;
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid id,
        [FromBody] ReviewClaimRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflow.ReviewAsync(
                id,
                request,
                User,
                cancellationToken);

            if (!result)
                return NotFound();

            return Ok(new
            {
                message = "Claim approved successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody] RejectClaimRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflow.RejectAsync(
                id,
                request,
                User,
                cancellationToken);

            if (!result)
                return NotFound();

            return Ok(new
            {
                message = "Claim rejected successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}