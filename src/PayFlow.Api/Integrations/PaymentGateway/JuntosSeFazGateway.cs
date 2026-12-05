using System.Net.Http.Json;
using PayFlow.Api.Entities;
using PayFlow.Api.Integrations.PaymentGateway.DTOs;
using PayFlow.Api.Services.Interfaces;

namespace PayFlow.Api.Integrations.PaymentGateway;

public sealed class JuntosSeFazGateway : IPaymentGateway
{
    private readonly HttpClient _httpClient;

    public JuntosSeFazGateway(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Payment> CreatePixPaymentAsync(
        decimal amount,
        string? reference,
        CancellationToken cancellationToken = default)
    {
        var request = new CreatePaymentRequest
        {
            Amount = amount,
            Reference = reference
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "payments",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var gatewayResponse = await response.Content
            .ReadFromJsonAsync<CreatePaymentResponse>(
                cancellationToken: cancellationToken);

        if (gatewayResponse is null)
            throw new InvalidOperationException(
                "The payment gateway returned an empty response.");

        var status = gatewayResponse.Status.ToLowerInvariant() switch
        {
            "pending" => PaymentStatus.Pending,
            "approved" => PaymentStatus.Approved,
            "declined" => PaymentStatus.Declined,
            "failed" => PaymentStatus.Failed,
            _ => throw new InvalidOperationException(
                $"Unknown payment status: {gatewayResponse.Status}")
        };

        return new Payment(
            gatewayResponse.Id,
            gatewayResponse.Amount,
            gatewayResponse.Reference,
            status,
            gatewayResponse.PixCode);
    }
}
