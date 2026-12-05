using PayFlow.Api.Entities;

namespace PayFlow.Api.Repositories.Interfaces;

public interface IPaymentRepository
{
    Task AddAsync(
        Payment payment,
        CancellationToken cancellationToken = default);

    Task<Payment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}