namespace PayFlow.Api.Entities;

public class Payment
{
    public Guid Id { get; private set; }
    public string GatewayPaymentId { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "BRL";
    public string? Reference { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? PixCode { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Payment()
    {
    }

    public Payment(
        string gatewayPaymentId,
        decimal amount,
        string? reference,
        PaymentStatus status,
        string? pixCode)
    {
        if (string.IsNullOrWhiteSpace(gatewayPaymentId))
            throw new ArgumentException("Gateway payment ID is required.", nameof(gatewayPaymentId));

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");

        Id = Guid.NewGuid();
        GatewayPaymentId = gatewayPaymentId;
        Amount = amount;
        Reference = reference;
        Status = status;
        PixCode = pixCode;
        CreatedAt = DateTime.UtcNow;
    }
}
