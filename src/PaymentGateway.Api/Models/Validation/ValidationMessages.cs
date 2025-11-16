using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Models.Validation;

public static class ValidationMessages
{
    public static string NotNull(string fieldName) => $"{fieldName} cannot be null";
    public static string Required(string fieldName) => $"{fieldName} is required";

    public const string CardNumberMustBeNumeric = $"{nameof(PostPaymentRequest.CardNumber)} must consist of only numbers";
    public const string CardNumberLengthOutOfRange = $"{nameof(PostPaymentRequest.CardNumber)} must be between 14 and 19 digits";
    public const string ExpiryMonthOutOfRange = $"{nameof(PostPaymentRequest.ExpiryMonth)} must be between 1 and 12";
    public const string ExpiryYearOutOfRange = $"{nameof(PostPaymentRequest.ExpiryYear)} must be a 4 digit number";
    public const string CurrencyCodeInvalid = $"{nameof(PostPaymentRequest.Currency)} must be a 3-letter ISO code";
    public const string CurrencyCodeNotRecognised = $"{nameof(PostPaymentRequest.Currency)}  is not recognised";
    public const string CvvLengthOutOfRange = $"{nameof(PostPaymentRequest.Cvv)} must be between 3 and 4 digits";
    public const string CardExpiryInvalid = "Card expiry date must not be in the past";
    public const string AmountMustBeGreatedThanZero = $"{nameof(PostPaymentRequest.Amount)} must be greater than zero";
}
