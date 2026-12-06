using System.Text.Json.Serialization;

namespace PayFlow.Api.Entities;

[JsonConverter(typeof(JsonStringEnumConverter<PaymentStatus>))]
public enum PaymentStatus
{
    Pending,
    Approved,
    Declined,
    Failed
}