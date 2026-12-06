using Microsoft.EntityFrameworkCore;
using PayFlow.Api.Data;
using System.Net.Http.Headers;
using PayFlow.Api.Integrations.PaymentGateway;
using PayFlow.Api.Services.Interfaces;
using PayFlow.Api.Repositories;
using PayFlow.Api.Repositories.Interfaces;
using PayFlow.Api.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

builder.Services.AddHttpClient<IPaymentGateway, JuntosSeFazGateway>((serviceProvider, httpClient) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();

    var baseUrl = configuration["JuntosSeFaz:BaseUrl"]
        ?? throw new InvalidOperationException("Juntos Se Faz BaseUrl is not configured.");

    var apiToken = configuration["JuntosSeFaz:ApiToken"]
        ?? throw new InvalidOperationException("Juntos Se Faz API token is not configured.");

    httpClient.BaseAddress = new Uri($"{baseUrl.TrimEnd('/')}/");

    httpClient.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", apiToken);
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddOpenApi();

builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPaymentService, PaymentService>();


var app = builder.Build();

app.MapOpenApi();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/openapi/v1.json",
        "PayFlow API v1");
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }