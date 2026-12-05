using System.Text.Json.Serialization;

namespace PayFlow.Api.Integrations.PaymentGateway.DTOs;

public sealed class CreatePaymentRequest
{
    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "BRL";

    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    [JsonPropertyName("method")]
    public string Method { get; init; } = "pix";
}
