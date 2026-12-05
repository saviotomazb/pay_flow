using PayFlow.Api.Entities;
using PayFlow.Api.Repositories.Interfaces;
using PayFlow.Api.Services.Interfaces;

namespace PayFlow.Api.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentGateway _paymentGateway;
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(
        IPaymentGateway paymentGateway,
        IPaymentRepository paymentRepository)
    {
        _paymentGateway = paymentGateway;
        _paymentRepository = paymentRepository;
    }

    public async Task<Payment> CreatePixPaymentAsync(
        decimal amount,
        string? reference,
        CancellationToken cancellationToken = default)
    {
        var payment = await _paymentGateway.CreatePixPaymentAsync(
            amount,
            reference,
            cancellationToken);

        await _paymentRepository.AddAsync(payment, cancellationToken);

        return payment;
    }

    public async Task<Payment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _paymentRepository.GetByIdAsync(id, cancellationToken);
    }
}