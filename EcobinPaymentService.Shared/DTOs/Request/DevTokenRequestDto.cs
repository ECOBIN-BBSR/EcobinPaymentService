
using System.ComponentModel.DataAnnotations;

namespace EcobinPaymentService.Shared.DTOs.Request;

public class DevTokenRequestDto
{
    [Required]
    public string Identity { get; set; } = string.Empty;

    [Range(typeof(long), "1", "9223372036854775807")]
    public long? UserId { get; set; }
}
