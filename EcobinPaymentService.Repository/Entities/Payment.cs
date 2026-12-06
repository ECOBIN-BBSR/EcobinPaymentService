
using EcobinPaymentService.Shared.Enums;

namespace EcobinPaymentService.Repository.Entities;

public class Payment
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long SellerId { get; set; }

    public long BuyerId { get; set; }

    public PaymentStatus Status { get; set; }
        = PaymentStatus.Pending;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? ActivatedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }
}
