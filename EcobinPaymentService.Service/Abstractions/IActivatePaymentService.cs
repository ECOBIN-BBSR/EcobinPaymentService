
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Service.Abstractions;

public interface IActivatePaymentService
{
    Task<PaymentDetailsResponseDto> HandleAsync(
        long id,
        CancellationToken cancellationToken = default);
}
