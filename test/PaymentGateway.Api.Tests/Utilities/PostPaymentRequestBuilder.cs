using PaymentGateway.Api.Enums;
using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Tests.Utilities;

internal class PostPaymentRequestBuilder
{
    private string? _cardNumber = "4242424242424242";
    private int _expiryMonth = DateTime.UtcNow.Month;
    private int _expiryYear = DateTime.UtcNow.Year + 1;
    private string? _currency = CurrencyCodes.USD.ToString();
    private int _amount = 100;
    private int _cvv = 123;

    public static PostPaymentRequestBuilder CreateDefaultValid() => new PostPaymentRequestBuilder();

    public PostPaymentRequestBuilder WithCardNumber(string? cardNumber)
    {
        _cardNumber = cardNumber;
        return this;
    }

    public PostPaymentRequestBuilder WithExpiryMonth(int month)
    {
        _expiryMonth = month;
        return this;
    }

    public PostPaymentRequestBuilder WithExpiryYear(int year)
    {
        _expiryYear = year;
        return this;
    }

    public PostPaymentRequestBuilder WithCurrency(string? currency)
    {
        _currency = currency ?? string.Empty;
        return this;
    }

    public PostPaymentRequestBuilder WithCurrency(CurrencyCodes? code)
    {
        _currency = code.ToString();
        return this;
    }

    public PostPaymentRequestBuilder WithAmount(int amount)
    {
        _amount = amount;
        return this;
    }

    public PostPaymentRequestBuilder WithCvv(int cvv)
    {
        _cvv = cvv;
        return this;
    }

    public PostPaymentRequest Build() => new PostPaymentRequest
    {
        CardNumber = _cardNumber,
        ExpiryMonth = _expiryMonth,
        ExpiryYear = _expiryYear,
        Currency = _currency,
        Amount = _amount,
        Cvv = _cvv
    };
}
