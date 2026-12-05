
using EcobinPaymentService.Shared.Enums;

namespace EcobinPaymentService.Shared.DTOs.Response;

public class PaymentDetailsResponseDto
{
    public long Id { get; set; }

    public long DeliveryId { get; set; }

    public Guid ProductId { get; set; }

    public long SellerId { get; set; }

    public long BuyerId { get; set; }

    public long CollectorId { get; set; }

    public decimal Amount { get; set; }

    public decimal? AmountReceived { get; set; }

    public string Currency { get; set; } = "INR";

    public PaymentMethod PaymentMethod { get; set; }

    public PaymentStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? ActivatedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }
}
