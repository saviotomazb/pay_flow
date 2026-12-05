using PayFlow.Api.Entities;

namespace PayFlow.Api.Services.Interfaces;

public interface IPaymentService
{
    Task<Payment> CreatePixPaymentAsync(
        decimal amount,
        string? reference,
        CancellationToken cancellationToken = default);

    Task<Payment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}