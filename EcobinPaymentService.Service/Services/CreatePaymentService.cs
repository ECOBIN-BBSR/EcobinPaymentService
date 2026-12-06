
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

        if (request.UserId <= 0 ||
            request.SellerId <= 0 ||
            request.BuyerId <= 0)
        {
            throw new ArgumentException(
                "UserId, SellerId and BuyerId must be positive.");
        }

        var payment = new Payment
        {
            UserId = request.UserId,
            SellerId = request.SellerId,
            BuyerId = request.BuyerId,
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
