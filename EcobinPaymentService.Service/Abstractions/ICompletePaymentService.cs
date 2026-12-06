
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Service.Abstractions;

public interface ICompletePaymentService
{
    Task<PaymentDetailsResponseDto> HandleAsync(
        long id,
        CancellationToken cancellationToken = default);
}
