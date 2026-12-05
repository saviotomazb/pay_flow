namespace PayFlow.Api.DTOs;

public sealed class CreatePaymentRequest
{
    public decimal Amount { get; init; }

    public string? Reference { get; init; }
}