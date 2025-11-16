using FluentAssertions;
using FluentAssertions.Execution;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Validation;
using PaymentGateway.Api.Services.Validation;
using PaymentGateway.Api.Tests.Utilities;

namespace PaymentGateway.Api.Tests;

public class PostPaymentRequestValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ValidatePaymentRequest_CardNumberNotPresent_ReturnsCardRequiredMessage(string? cardNumber)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithCardNumber(cardNumber)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be(ValidationMessages.Required(nameof(PostPaymentRequest.CardNumber)));
        }
    }

    [Theory]
    [InlineData("abcd1234efgh5678")]
    [InlineData("1234-5678-9012-3456")]
    [InlineData("!@#$%^&*()")]
    [InlineData("1234 5678 9012 3456")]
    public void ValidatePaymentRequest_CardNumberNonNumeric_ReturnsCardInvalidMessage(string cardNumber)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithCardNumber(cardNumber)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be(ValidationMessages.CardNumberMustBeNumeric);
        }
    }

    [Theory]
    [InlineData("9")]
    [InlineData("1232")]
    [InlineData("2464212")]
    [InlineData("123412315651341212312")]
    [InlineData("238840928348188091923801812312365324234")]
    public void ValidatePaymentRequest_CardNumberLengthOutOfRange_ReturnsCardNumberLengthOutOfRangeMessage(string cardNumber)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithCardNumber(cardNumber)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be(ValidationMessages.CardNumberLengthOutOfRange);
        }
    }

    [Theory]
    [InlineData(-1312)]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(100)]
    [InlineData(1234711123)]
    public void ValidatePaymentRequest_ExpiryMonthOutOfRange_ReturnsExpiryMonthRequiredMessage(int expiryMonth)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithExpiryMonth(expiryMonth)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be(ValidationMessages.ExpiryMonthOutOfRange);
        }
    }

    [Theory]
    [InlineData(-1312)]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(999)]
    [InlineData(1823182123)]
    [InlineData(10000)]
    public void ValidatePaymentRequest_ExpiryYearOutOfRange_ReturnsExpiryYearOutOfRangeMessage(int expiryYear)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithExpiryYear(expiryYear)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Select(x => x.ErrorMessage)
                .Should().Contain(ValidationMessages.ExpiryYearOutOfRange);
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ValidatePaymentRequest_CurrencyIsEmpty_ReturnsCurrencyIsRequiredMessage(string? currency)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithCurrency(currency)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be(ValidationMessages.Required(nameof(PostPaymentRequest.Currency)));
        }
    }

    [Theory]
    [InlineData("US")]
    [InlineData("USDA")]
    [InlineData("123112")]
    [InlineData("USWED")]
    [InlineData("ghrsdawawd")]
    [InlineData("p")]
    public void ValidatePaymentRequest_CurrencyInvalid_ReturnsCurrencyCodeInvalidMessage(string currency)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithCurrency(currency)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be(ValidationMessages.CurrencyCodeInvalid);
        }
    }

    [Theory]
    [InlineData("AUD")]
    [InlineData("CAD")]
    [InlineData("JPY")]
    public void ValidatePaymentRequest_CurrencyNotRecognised_ReturnsCurrencyCodeNotRecognisedMessage(string currency)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithCurrency(currency)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be(ValidationMessages.CurrencyCodeNotRecognised);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(-1823198237)]
    public void ValidatePaymentRequest_AmountNotPositive_ReturnsAmountMustBeGreaterThanZeroMessage(int amount)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithAmount(amount)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Select(e => e.ErrorMessage)
                .Should().Contain(ValidationMessages.AmountMustBeGreatedThanZero);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    [InlineData(10000)]
    [InlineData(-1)]
    public void ValidatePaymentRequest_CvvOutOfRange_ReturnsCvvLengthOutOfRangeMessage(int cvv)
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithCvv(cvv)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be(ValidationMessages.CvvLengthOutOfRange);
        }
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    public void ValidatePaymentRequest_ExpiryInPast_ReturnsCardExpiryInvalidMessage(int yearOffset, int monthOffset)
    {
        var (month, year) = DateHelper.GetValidDateInPast(yearOffset, monthOffset);

        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithExpiryYear(year)
            .WithExpiryMonth(month)
            .Build();

        var validationResult = new PostPaymentRequestValidator().Validate(request);

        using (new AssertionScope())
        {
            validationResult.IsValid.Should().BeFalse();
            validationResult.Errors.Select(e => e.ErrorMessage)
                .Should().Contain(ValidationMessages.CardExpiryInvalid);
        }
    }
}
