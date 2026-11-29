using System.ComponentModel.DataAnnotations;

namespace HealthcareClaims.Application.DTOs;

public class CreateClaimRequest
{
    [Required]
    [StringLength(100)]
    public string MemberId { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ProviderId { get; set; } = string.Empty;

    [Range(0.01, 10000000)]
    public decimal ClaimAmount { get; set; }

    [Required]
    [StringLength(20)]
    public string DiagnosisCode { get; set; } = string.Empty;
}