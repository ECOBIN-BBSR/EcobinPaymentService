
using EcobinPaymentService.Repository.Abstractions;
using EcobinPaymentService.Service.Abstractions;
using EcobinPaymentService.Service.Mappings;
using EcobinPaymentService.Shared.DTOs.Response;
using EcobinPaymentService.Shared.Enums;

namespace EcobinPaymentService.Service.Services;

public class ActivatePaymentService : IActivatePaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivatePaymentService(
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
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

        if (payment.Status == PaymentStatus.Active)
        {
            return PaymentMapper.ToResponseDto(payment);
        }

        if (payment.Status != PaymentStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only a pending payment can be activated.");
        }

        payment.Status = PaymentStatus.Active;
        payment.ActivatedAt = DateTimeOffset.UtcNow;

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return PaymentMapper.ToResponseDto(payment);
    }
}
