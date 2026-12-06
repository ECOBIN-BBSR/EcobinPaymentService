
using EcobinPaymentService.Shared.Enums;

namespace EcobinPaymentService.Shared.DTOs.Response;

public class PaymentDetailsResponseDto
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long SellerId { get; set; }

    public long BuyerId { get; set; }

    public PaymentStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? ActivatedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }
}
