
using EcobinPaymentService.Repository.Entities;

namespace EcobinPaymentService.Repository.Abstractions;

public interface IPaymentRepository
{
    Task AddAsync(
        Payment payment,
        CancellationToken cancellationToken = default);

    Task<Payment?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<List<Payment>> GetByUserIdAsync(
        long userId,
        CancellationToken cancellationToken = default);

    Task<List<Payment>> GetBySellerIdAsync(
        long sellerId,
        CancellationToken cancellationToken = default);

    Task<List<Payment>> GetByBuyerIdAsync(
        long buyerId,
        CancellationToken cancellationToken = default);
}
