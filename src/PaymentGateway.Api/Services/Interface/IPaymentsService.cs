using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Services.Interface;

public interface IPaymentsService
{
    GetPaymentResponse? GetPayment(Guid id);
    Task<PostPaymentResponse> MakePayment(PostPaymentRequest paymentRequest);
}
