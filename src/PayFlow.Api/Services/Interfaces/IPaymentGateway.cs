using PayFlow.Api.Entities;

namespace PayFlow.Api.Services.Interfaces;

public interface IPaymentGateway
{
    Task<Payment> CreatePixPaymentAsync(
        decimal amount,
        string? reference,
        CancellationToken cancellationToken = default);
}
