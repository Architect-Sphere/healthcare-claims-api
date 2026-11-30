using HealthcareClaims.Application.DTOs;
using HealthcareClaims.Application.Services;
using HealthcareClaims.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareClaims.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClaimsController : ControllerBase
{
    private readonly ClaimService _claimService;

    public ClaimsController(ClaimService claimService)
    {
        _claimService = claimService;
    }

    [HttpPost]
    [Authorize(Policy = "CanSubmitClaims")]
    public async Task<IActionResult> Create(
        [FromBody] CreateClaimRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _claimService.CreateAsync(
            request,
            cancellationToken);

        return StatusCode(201, result);
    }

    [HttpGet]
    [Authorize(Roles =
        AppRoles.Admin + "," +
        AppRoles.Provider + "," +
        AppRoles.ClaimsReviewer)]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var claims = await _claimService.GetAllAsync(
            cancellationToken);

        return Ok(claims);
    }
}