using System.Text.RegularExpressions;
using FluentValidation;
using PaymentGateway.Api.Enums;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Validation;

namespace PaymentGateway.Api.Services.Validation;

public class PostPaymentRequestValidator : AbstractValidator<PostPaymentRequest>
{
    public PostPaymentRequestValidator()
    {
        RuleFor(x => x)
            .Must(NotBeExpired)
            .WithMessage(ValidationMessages.CardExpiryInvalid);

        RuleFor(x => x.CardNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required(nameof(PostPaymentRequest.CardNumber)))
            .Matches(NumericRegex)
            .WithMessage(ValidationMessages.CardNumberMustBeNumeric)
            .Length(14, 19)
            .WithMessage(ValidationMessages.CardNumberLengthOutOfRange);

        RuleFor(x => x.ExpiryMonth)
            .InclusiveBetween(1, 12)
            .WithMessage(ValidationMessages.ExpiryMonthOutOfRange);

        RuleFor(x => x.ExpiryYear)
            .InclusiveBetween(1000, 9999)
            .WithMessage(ValidationMessages.ExpiryYearOutOfRange);

        RuleFor(x => x.Currency)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required(nameof(PostPaymentRequest.Currency)))
            .Must(x => x.Length == 3)
            .WithMessage(ValidationMessages.CurrencyCodeInvalid)
            .Must(BeValidCurrency)
            .WithMessage(ValidationMessages.CurrencyCodeNotRecognised);

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage(ValidationMessages.AmountMustBeGreatedThanZero);

        RuleFor(x => x.Cvv)
            .InclusiveBetween(100, 9999)
            .WithMessage(ValidationMessages.CvvLengthOutOfRange);
    }

    private readonly string NumericRegex = "^[0-9]+$";

    private bool NotBeExpired(PostPaymentRequest? request)
    {
        if (request == null)
        {
            return false;
        }

        var now = DateTime.UtcNow;
        if (request.ExpiryYear > now.Year)
        {
            return true;
        }

        if (request.ExpiryYear == now.Year)
        {
            return request.ExpiryMonth >= now.Month;
        }

        return false;
    }

    private bool BeValidCurrency(string? currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            return false;
        }

        return Enum.TryParse<CurrencyCodes>(currency.Trim(), ignoreCase: true, out _);
    }
}
