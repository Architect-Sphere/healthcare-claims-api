using System.ComponentModel.DataAnnotations;

namespace HealthcareClaims.Application.DTOs;

public class RejectClaimRequest
{
    [Required]
    [StringLength(500, MinimumLength = 5)]
    public string RejectionReason { get; set; } = string.Empty;
}