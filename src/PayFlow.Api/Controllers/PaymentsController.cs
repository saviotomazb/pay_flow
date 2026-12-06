using Microsoft.AspNetCore.Mvc;
using PayFlow.Api.DTOs;
using PayFlow.Api.Services.Interfaces;
using System.Net.Http;

namespace PayFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> Create(
        [FromBody] CreatePaymentRequest request,
        CancellationToken cancellationToken)
    {
        PayFlow.Api.Entities.Payment payment;

        try
        {
            payment = await _paymentService.CreatePixPaymentAsync(
                request.Amount,
                request.Reference,
                cancellationToken);
        }
        catch (HttpRequestException)
        {
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Payment gateway error",
                detail: "The payment gateway could not process the request.");
        }

        var response = new PaymentResponse
        {
            Id = payment.Id,
            GatewayPaymentId = payment.GatewayPaymentId,
            Amount = payment.Amount,
            Currency = payment.Currency,
            Reference = payment.Reference,
            Status = payment.Status,
            PixCode = payment.PixCode,
            CreatedAt = payment.CreatedAt
        };

        return Created($"/api/payments/{payment.Id}", response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PaymentResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var payment = await _paymentService.GetByIdAsync(
            id,
            cancellationToken);

        if (payment is null)
            return NotFound();

        var response = new PaymentResponse
        {
            Id = payment.Id,
            GatewayPaymentId = payment.GatewayPaymentId,
            Amount = payment.Amount,
            Currency = payment.Currency,
            Reference = payment.Reference,
            Status = payment.Status,
            PixCode = payment.PixCode,
            CreatedAt = payment.CreatedAt
        };

        return Ok(response);
    }
}