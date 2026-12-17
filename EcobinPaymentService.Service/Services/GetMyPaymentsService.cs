
using EcobinPaymentService.Repository.Abstractions;
using EcobinPaymentService.Repository.Entities;
using EcobinPaymentService.Service.Abstractions;
using EcobinPaymentService.Service.Mappings;
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Service.Services;

public class GetMyPaymentsService : IGetMyPaymentsService
{
    private readonly IPaymentRepository _paymentRepository;

    public GetMyPaymentsService(
        IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<List<PaymentDetailsResponseDto>> HandleAsync(
        long userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            throw new ArgumentException(
                "User ID must be positive.");
        }

        if (string.IsNullOrWhiteSpace(role))
        {
            throw new ArgumentException(
                "User role is required.");
        }

        List<Payment> payments = role.Trim().ToLowerInvariant() switch
        {
            "collector" => await _paymentRepository.GetByBuyerIdAsync(
                userId, cancellationToken),

            "seller" => await _paymentRepository.GetBySellerIdAsync(
                userId, cancellationToken),

            _ => throw new UnauthorizedAccessException(
                "User role is not authorized to access payments.")
        };

        return payments
            .Select(PaymentMapper.ToResponseDto)
            .ToList();
    }
}
