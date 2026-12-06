
using EcobinPaymentService.Shared.DTOs.Request;
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Service.Abstractions;

public interface ICreatePaymentService
{
    Task<PaymentDetailsResponseDto> HandleAsync(
        CreatePaymentRequestDto request,
        CancellationToken cancellationToken = default);
}
