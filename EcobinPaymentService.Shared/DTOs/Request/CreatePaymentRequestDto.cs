
using System.ComponentModel.DataAnnotations;

namespace EcobinPaymentService.Shared.DTOs.Request;

public class CreatePaymentRequestDto
{
    [Range(typeof(long), "1", "9223372036854775807")]
    public long UserId { get; set; }

    [Range(typeof(long), "1", "9223372036854775807")]
    public long SellerId { get; set; }

    [Range(typeof(long), "1", "9223372036854775807")]
    public long BuyerId { get; set; }
}
