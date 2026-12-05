
using EcobinPaymentService.Shared.Enums;

namespace EcobinPaymentService.Shared.DTOs.Response;

public class PaymentStatusHistoryResponseDto
{
    public long Id { get; set; }

    public long PaymentId { get; set; }

    public PaymentStatus? PreviousStatus { get; set; }

    public PaymentStatus NewStatus { get; set; }

    public long? ChangedByUserId { get; set; }

    public string? ChangedByService { get; set; }

    public DateTimeOffset ChangedAt { get; set; }

    public string? Remarks { get; set; }
}
