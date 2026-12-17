
using EcobinPaymentService.Repository.Abstractions;
using EcobinPaymentService.Repository.Entities;
using EcobinPaymentService.Service.Abstractions;
using EcobinPaymentService.Service.Mappings;
using EcobinPaymentService.Shared.DTOs.Request;
using EcobinPaymentService.Shared.DTOs.Response;
using EcobinPaymentService.Shared.Enums;

namespace EcobinPaymentService.Service.Services;

public class CreatePaymentService : ICreatePaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentService(
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PaymentDetailsResponseDto> HandleAsync(
        CreatePaymentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.BidId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid BidId is required.");
        }

        if (request.SellerId <= 0 ||
            request.CollectorId <= 0)
        {
            throw new ArgumentException(
                "SellerId and CollectorId must be positive.");
        }

        var existingPayment =
            await _paymentRepository.GetByBidIdAsync(
                request.BidId, cancellationToken);

        if (existingPayment != null)
        {
            throw new InvalidOperationException(
                "A payment already exists for this bid.");
        }

        var payment = new Payment
        {
            BidId = request.BidId,
            SellerId = request.SellerId,
            BuyerId = request.CollectorId,
            Status = PaymentStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow,
            ActivatedAt = null,
            CompletedAt = null
        };

        await _paymentRepository.AddAsync(
            payment, cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return PaymentMapper.ToResponseDto(payment);
    }
}
