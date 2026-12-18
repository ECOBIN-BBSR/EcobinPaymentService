
using System.ComponentModel.DataAnnotations;

namespace EcobinPaymentService.Shared.DTOs.Request;

public class CreatePaymentRequestDto
{
    [Required]
    public Guid BidId { get; set; }

    [Range(typeof(long), "1", "9223372036854775807")]
    public long SellerId { get; set; }

    [Range(typeof(long), "1", "9223372036854775807")]
    public long CollectorId { get; set; }
}
