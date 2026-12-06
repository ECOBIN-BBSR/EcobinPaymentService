
using EcobinPaymentService.Repository.Abstractions;
using EcobinPaymentService.Service.Abstractions;
using EcobinPaymentService.Service.Mappings;
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Service.Services;

public class GetPaymentByIdService : IGetPaymentByIdService
{
    private readonly IPaymentRepository _paymentRepository;

    public GetPaymentByIdService(
        IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<PaymentDetailsResponseDto> HandleAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ArgumentException(
                "Payment ID must be positive.");
        }

        var payment = await _paymentRepository.GetByIdAsync(
            id, cancellationToken);

        if (payment is null)
        {
            throw new KeyNotFoundException(
                $"Payment with ID {id} was not found.");
        }

        return PaymentMapper.ToResponseDto(payment);
    }
}
