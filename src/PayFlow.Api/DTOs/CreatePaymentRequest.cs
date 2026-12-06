using System.ComponentModel.DataAnnotations;

namespace PayFlow.Api.DTOs;

public sealed class CreatePaymentRequest
{
    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ErrorMessage = "Amount must be greater than zero.",
        ParseLimitsInInvariantCulture = true)]
    public decimal Amount { get; init; }

    public string? Reference { get; init; }
}
