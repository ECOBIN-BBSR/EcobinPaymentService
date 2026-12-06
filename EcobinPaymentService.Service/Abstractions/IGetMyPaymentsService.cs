
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Service.Abstractions;

public interface IGetMyPaymentsService
{
    Task<List<PaymentDetailsResponseDto>> HandleAsync(
        long userId,
        string role,
        CancellationToken cancellationToken = default);
}
