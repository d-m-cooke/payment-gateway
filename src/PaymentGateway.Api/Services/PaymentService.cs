using FluentValidation;
using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services.Interface;
using PaymentGateway.Api.Services.Validation;

namespace PaymentGateway.Api.Services;

public class PaymentService(
    PaymentsRepository paymentsRepository,
    IPaymentClient paymentClient) : IPaymentsService
{

    public GetPaymentResponse? GetPayment(Guid id)
    {
        var payment = paymentsRepository.Get(id);
        return payment;
    }

    public async Task<PostPaymentResponse> MakePayment(PostPaymentRequest paymentRequest)
    {
        var validationResult = new PostPaymentRequestValidator().Validate(paymentRequest);

        if (!validationResult.IsValid)
        {
            // In real implementation log validation details here - Store invalid payload in audit DB with details
            // Do not want to cause database exception with invalid data
            throw new ValidationException(validationResult.Errors);
        }

        PaymentStatus paymentStatus;

        try
        {
            var clientResponse = await paymentClient.ProcessPayment(paymentRequest);
            paymentStatus = clientResponse.Authorized ? PaymentStatus.Authorized : PaymentStatus.Declined;
        }
        catch (HttpRequestException)
        {
            paymentStatus = PaymentStatus.Rejected;
        }

        var result = MapResponse(paymentRequest, paymentStatus);

        paymentsRepository.Add(result);

        return result;
    }

    // Consider moving to a utilities/helpers class
    private static int GetLastFourDigitsAsInt(string? cardNumber)
    {
        if (string.IsNullOrEmpty(cardNumber))
        {
            return 0;
        }

        var trimmed = cardNumber.Trim();

        var last4 = trimmed.Length <= 4 ? trimmed : trimmed[^4..];

        return int.TryParse(last4, out var result) ? result : 0;
    }

    private static PostPaymentResponse MapResponse(PostPaymentRequest paymentRequest, PaymentStatus status) =>
        new()
        {
            Id = Guid.NewGuid(),
            Amount = paymentRequest.Amount,
            Currency = paymentRequest.Currency,
            CardNumberLastFour = GetLastFourDigitsAsInt(paymentRequest.CardNumber),
            ExpiryMonth = paymentRequest.ExpiryMonth,
            ExpiryYear = paymentRequest.ExpiryYear,
            Status = status
        };
}
