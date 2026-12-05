using PayFlow.Api.Entities;

namespace PayFlow.Api.DTOs;

public sealed class PaymentResponse
{
    public Guid Id { get; init; }
    public string GatewayPaymentId { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string? Reference { get; init; }
    public PaymentStatus Status { get; init; }
    public string? PixCode { get; init; }
    public DateTime CreatedAt { get; init; }
}