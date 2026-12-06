
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Service.Abstractions;

public interface IGetPaymentByIdService
{
    Task<PaymentDetailsResponseDto> HandleAsync(
        long id,
        CancellationToken cancellationToken = default);
}
