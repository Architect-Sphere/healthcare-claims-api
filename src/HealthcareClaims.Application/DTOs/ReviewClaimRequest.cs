using System.ComponentModel.DataAnnotations;

namespace HealthcareClaims.Application.DTOs;

public class ReviewClaimRequest
{
    [Required]
    public string Comments { get; set; } = string.Empty;
}