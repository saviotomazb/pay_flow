using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using PayFlow.Api.DTOs;
using PayFlow.Api.Entities;
using PayFlow.Tests.Integration;
using Xunit;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PayFlow.Tests.Integration.Controllers;

public class PaymentsControllerTests
{

    private static readonly JsonSerializerOptions JsonOptions =
    new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task Create_WhenRequestIsValid_ReturnsCreated()
    {
        // Arrange
        using var factory = new PayFlowWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new
        {
            Amount = 39.90m,
            Reference = "payment-001"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/Payments",
            request);

        var result = await response.Content
            .ReadFromJsonAsync<PaymentResponse>(JsonOptions);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(39.90m, result.Amount);
        Assert.Equal("payment-001", result.Reference);
        Assert.Equal(PaymentStatus.Pending, result.Status);
        Assert.Equal("gateway-test-001", result.GatewayPaymentId);
    }

    [Fact]
    public async Task Create_WhenAmountIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        using var factory = new PayFlowWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new
        {
            Amount = -10m,
            Reference = "payment-invalid"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/Payments",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_WhenPaymentExists_ReturnsOk()
    {
        // Arrange
        using var factory = new PayFlowWebApplicationFactory();
        using var client = factory.CreateClient();

        var payment = new Payment(
            "gateway-test-001",
            39.90m,
            "payment-001",
            PaymentStatus.Pending,
            "SIMULATED_PIX_CODE");

        var repository = factory.Services
            .GetRequiredService<FakePaymentRepository>();

        await repository.AddAsync(payment);

        // Act
        var response = await client.GetAsync(
            $"/api/Payments/{payment.Id}");

        var result = await response.Content
            .ReadFromJsonAsync<PaymentResponse>(JsonOptions);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(payment.Id, result.Id);
        Assert.Equal(payment.GatewayPaymentId, result.GatewayPaymentId);
        Assert.Equal(payment.Amount, result.Amount);
    }

    [Fact]
    public async Task GetById_WhenPaymentDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        using var factory = new PayFlowWebApplicationFactory();
        using var client = factory.CreateClient();

        var paymentId = Guid.NewGuid();

        // Act
        var response = await client.GetAsync(
            $"/api/Payments/{paymentId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_WhenGatewayFails_ReturnsBadGateway()
    {
        // Arrange
        using var factory = new PayFlowWebApplicationFactory();
        using var client = factory.CreateClient();

        var gateway = factory.Services
            .GetRequiredService<FakePaymentGateway>();

        gateway.ShouldFail = true;

        var request = new
        {
            Amount = 39.90m,
            Reference = "payment-gateway-error"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/Payments",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
    }
}
