namespace PaymentGateway.Api.Models.Requests;

public record ClientRequestPayload(
    string CardNumber, 
    string ExpiryDate,
    string Currency,
    int Amount,
    int Cvv);