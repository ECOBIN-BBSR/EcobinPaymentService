
using System.Globalization;
using EcobinPaymentService.Repository.Entities;
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Service.Mappings;

public static class PaymentMapper
{
    private static readonly TimeSpan IstOffset =
        TimeSpan.FromMinutes(330);

    private const string DateTimeFormat =
        "dd MMM yyyy, hh:mm:ss tt 'IST'";

    private static string FormatTimestamp(DateTimeOffset timestamp)
    {
        return timestamp
            .ToOffset(IstOffset)
            .ToString(DateTimeFormat, CultureInfo.InvariantCulture);
    }

    public static PaymentDetailsResponseDto ToResponseDto(
        Payment payment)
    {
        return new PaymentDetailsResponseDto
        {
            Id = payment.Id,
            UserId = payment.UserId,
            SellerId = payment.SellerId,
            BuyerId = payment.BuyerId,
            Status = payment.Status,

            CreatedAt = FormatTimestamp(payment.CreatedAt),

            ActivatedAt = payment.ActivatedAt.HasValue
                ? FormatTimestamp(payment.ActivatedAt.Value)
                : null,

            CompletedAt = payment.CompletedAt.HasValue
                ? FormatTimestamp(payment.CompletedAt.Value)
                : null
        };
    }
}
