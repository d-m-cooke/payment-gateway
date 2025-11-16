using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Models.Responses;

public class ClientResponse
{
    [JsonPropertyName("authorized")]
    public bool Authorized { get; set; }
}
