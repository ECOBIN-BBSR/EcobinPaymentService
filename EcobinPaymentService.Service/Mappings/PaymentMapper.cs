
using EcobinPaymentService.Repository.Entities;
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Service.Mappings;

public static class PaymentMapper
{
    private static readonly TimeSpan IstOffset =
        TimeSpan.FromMinutes(330);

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

            CreatedAt = payment.CreatedAt
                .ToOffset(IstOffset),

            ActivatedAt = payment.ActivatedAt
                ?.ToOffset(IstOffset),

            CompletedAt = payment.CompletedAt
                ?.ToOffset(IstOffset)
        };
    }
}
