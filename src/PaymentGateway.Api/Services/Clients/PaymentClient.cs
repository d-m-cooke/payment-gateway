using System.Text.Json;
using Microsoft.Extensions.Options;
using PaymentGateway.Api.Models.Configuration;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services.Interface;

namespace PaymentGateway.Api.Services.Clients;

public class PaymentClient(IOptions<ClientConfiguration> clientConfigOptions,
    HttpClient httpClient) : IPaymentClient
{
    private readonly ClientConfiguration _clientConfig = clientConfigOptions.Value;
    private readonly HttpClient _httpClient = httpClient;

    public async Task<ClientResponse> ProcessPayment(PostPaymentRequest request)
    {
        var payload = CreatePayload(request);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        var response = await _httpClient.PostAsJsonAsync(_clientConfig.ClientUrl, payload, jsonOptions);

        try
        {
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException)
        {
            // Log exception 
            // Ideal implementation we can use exception handling middle ware to have universal exception handling
            throw;
        }

        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ClientResponse>(json);

        return result ?? new ClientResponse { Authorized = false };
    }

    private static ClientRequestPayload CreatePayload(PostPaymentRequest request) =>
        new (request.CardNumber,
            $"{request.ExpiryMonth}/{request.ExpiryYear}",
            request.Currency,
            request.Amount,
            request.Cvv);
}
