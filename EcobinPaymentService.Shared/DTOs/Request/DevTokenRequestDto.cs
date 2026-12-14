
using System.ComponentModel.DataAnnotations;

namespace EcobinPaymentService.Shared.DTOs.Request;

public class DevTokenRequestDto
{
    [Required]
    public string Identity { get; set; } = string.Empty;
}
