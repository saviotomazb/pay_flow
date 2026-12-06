using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PayFlow.Api.Entities;
using PayFlow.Api.Repositories.Interfaces;
using PayFlow.Api.Services.Interfaces;

namespace PayFlow.Tests.Integration;

public sealed class PayFlowWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IPaymentGateway>();
            services.RemoveAll<IPaymentRepository>();

            services.AddSingleton<FakePaymentGateway>();
            services.AddSingleton<IPaymentGateway>(
                provider => provider.GetRequiredService<FakePaymentGateway>());

            services.AddSingleton<FakePaymentRepository>();
            services.AddSingleton<IPaymentRepository>(
                provider => provider.GetRequiredService<FakePaymentRepository>());
        });
    }
}

public sealed class FakePaymentGateway : IPaymentGateway
{
    public Payment? PaymentToReturn { get; set; }
    public bool ShouldFail { get; set; }

    public Task<Payment> CreatePixPaymentAsync(
        decimal amount,
        string? reference,
        CancellationToken cancellationToken = default)
    {
        if (ShouldFail)
        {
            throw new HttpRequestException("Gateway unavailable");
        }

        PaymentToReturn = new Payment(
            "gateway-test-001",
            amount,
            reference,
            PaymentStatus.Pending,
            "SIMULATED_PIX_CODE");

        return Task.FromResult(PaymentToReturn);
    }
}

public sealed class FakePaymentRepository : IPaymentRepository
{
    private readonly Dictionary<Guid, Payment> _payments = [];

    public Task AddAsync(
        Payment payment,
        CancellationToken cancellationToken = default)
    {
        _payments[payment.Id] = payment;
        return Task.CompletedTask;
    }

    public Task<Payment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _payments.TryGetValue(id, out var payment);
        return Task.FromResult(payment);
    }
}
