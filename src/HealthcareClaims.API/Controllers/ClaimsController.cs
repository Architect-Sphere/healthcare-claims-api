using HealthcareClaims.Application.DTOs;
using HealthcareClaims.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareClaims.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClaimsController : ControllerBase
{
    private readonly ClaimService _claimService;

    public ClaimsController(ClaimService claimService)
    {
        _claimService = claimService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateClaimRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _claimService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetAll),
            new { id = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var claims = await _claimService.GetAllAsync(
            cancellationToken);

        return Ok(claims);
    }
}