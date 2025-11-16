using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Services.Interface;

public interface IPaymentClient
{
    Task<ClientResponse> ProcessPayment(PostPaymentRequest payment);
}
