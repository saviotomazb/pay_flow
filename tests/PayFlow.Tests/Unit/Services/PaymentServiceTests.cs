using System.Net.Http;
using PayFlow.Api.Entities;
using PayFlow.Api.Repositories.Interfaces;
using PayFlow.Api.Services;
using PayFlow.Api.Services.Interfaces;
using Xunit;

namespace PayFlow.Tests.Unit.Services;

public class PaymentServiceTests
{
    [Fact]
    public async Task CreatePixPaymentAsync_WhenSuccessful_CreatesAndPersistsPayment()
    {
        // Arrange
        const decimal amount = 39.90m;
        const string reference = "payment-001";

        var payment = new Payment(
            "gateway-001",
            amount,
            reference,
            PaymentStatus.Pending,
            "pix-code");

        var gateway = new FakePaymentGateway
        {
            PaymentToReturn = payment
        };

        var repository = new FakePaymentRepository();
        var service = new PaymentService(gateway, repository);

        // Act
        var result = await service.CreatePixPaymentAsync(amount, reference);

        // Assert
        Assert.Same(payment, result);

        Assert.Equal(1, gateway.CreateCalls);
        Assert.Equal(amount, gateway.ReceivedAmount);
        Assert.Equal(reference, gateway.ReceivedReference);

        Assert.Equal(1, repository.AddCalls);
        Assert.Same(payment, repository.AddedPayment);
    }

    [Fact]
    public async Task CreatePixPaymentAsync_WhenGatewayFails_PropagatesExceptionWithoutPersisting()
    {
        // Arrange
        var expectedException = new HttpRequestException("Gateway unavailable");

        var gateway = new FakePaymentGateway
        {
            ExceptionToThrow = expectedException
        };

        var repository = new FakePaymentRepository();
        var service = new PaymentService(gateway, repository);

        // Act
        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => service.CreatePixPaymentAsync(39.90m, "payment-001"));

        // Assert
        Assert.Same(expectedException, exception);
        Assert.Equal(1, gateway.CreateCalls);
        Assert.Equal(0, repository.AddCalls);
    }

    [Fact]
    public async Task GetByIdAsync_WhenPaymentExists_ReturnsPayment()
    {
        // Arrange
        var paymentId = Guid.NewGuid();

        var payment = new Payment(
            "gateway-001",
            39.90m,
            "payment-001",
            PaymentStatus.Pending,
            "pix-code");

        var repository = new FakePaymentRepository
        {
            PaymentToReturn = payment
        };

        var service = new PaymentService(
            new FakePaymentGateway(),
            repository);

        // Act
        var result = await service.GetByIdAsync(paymentId);

        // Assert
        Assert.Same(payment, result);
        Assert.Equal(1, repository.GetCalls);
        Assert.Equal(paymentId, repository.RequestedId);
    }

    [Fact]
    public async Task GetByIdAsync_WhenPaymentDoesNotExist_ReturnsNull()
    {
        // Arrange
        var paymentId = Guid.NewGuid();

        var repository = new FakePaymentRepository();

        var service = new PaymentService(
            new FakePaymentGateway(),
            repository);

        // Act
        var result = await service.GetByIdAsync(paymentId);

        // Assert
        Assert.Null(result);
        Assert.Equal(1, repository.GetCalls);
        Assert.Equal(paymentId, repository.RequestedId);
    }

    private sealed class FakePaymentGateway : IPaymentGateway
    {
        public Payment? PaymentToReturn { get; init; }
        public Exception? ExceptionToThrow { get; init; }

        public int CreateCalls { get; private set; }
        public decimal ReceivedAmount { get; private set; }
        public string? ReceivedReference { get; private set; }

        public Task<Payment> CreatePixPaymentAsync(
            decimal amount,
            string? reference,
            CancellationToken cancellationToken = default)
        {
            CreateCalls++;
            ReceivedAmount = amount;
            ReceivedReference = reference;

            if (ExceptionToThrow is not null)
                return Task.FromException<Payment>(ExceptionToThrow);

            return Task.FromResult(PaymentToReturn!);
        }
    }

    private sealed class FakePaymentRepository : IPaymentRepository
    {
        public Payment? PaymentToReturn { get; init; }

        public int AddCalls { get; private set; }
        public int GetCalls { get; private set; }

        public Payment? AddedPayment { get; private set; }
        public Guid RequestedId { get; private set; }

        public Task AddAsync(
            Payment payment,
            CancellationToken cancellationToken = default)
        {
            AddCalls++;
            AddedPayment = payment;

            return Task.CompletedTask;
        }

        public Task<Payment?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            GetCalls++;
            RequestedId = id;

            return Task.FromResult(PaymentToReturn);
        }
    }
}
