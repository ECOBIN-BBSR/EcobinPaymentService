
using System.ComponentModel.DataAnnotations;

namespace EcobinPaymentService.Shared.DTOs.Request;

public class CreatePaymentRequestDto
{
    [Range(1, long.MaxValue)]
    public long DeliveryId { get; set; }

    public Guid ProductId { get; set; }

    [Range(1, long.MaxValue)]
    public long SellerId { get; set; }

    [Range(1, long.MaxValue)]
    public long BuyerId { get; set; }

    [Range(1, long.MaxValue)]
    public long CollectorId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Amount { get; set; }
}
