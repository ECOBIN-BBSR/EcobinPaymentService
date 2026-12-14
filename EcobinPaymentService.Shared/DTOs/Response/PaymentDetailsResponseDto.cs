
using EcobinPaymentService.Shared.Enums;

namespace EcobinPaymentService.Shared.DTOs.Response;

public class PaymentDetailsResponseDto
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long SellerId { get; set; }

    public long BuyerId { get; set; }

    public PaymentStatus Status { get; set; }

    public string CreatedAt { get; set; } = string.Empty;

    public string? ActivatedAt { get; set; }

    public string? CompletedAt { get; set; }
}
