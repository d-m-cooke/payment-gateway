using FluentAssertions;
using FluentAssertions.Execution;
using FluentValidation;
using Moq;
using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;
using PaymentGateway.Api.Services.Interface;
using PaymentGateway.Api.Tests.Utilities;

namespace PaymentGateway.Api.Tests;

public class PaymentsServiceTests
{
    [Fact]
    public async Task MakePayment_ValidRequestAuthorisedResponse_ReturnsPostPaymentResponseWithAuthorisedStatus()
    {
        var mockPaymentClient = new Mock<IPaymentClient>();
        mockPaymentClient.Setup(x => x.ProcessPayment(It.IsAny<PostPaymentRequest>()))
            .ReturnsAsync(new ClientResponse
            {
                Authorized = true
            });

        var paymentService = new PaymentService(new PaymentsRepository(), mockPaymentClient.Object);

        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .Build();

        var result = await paymentService.MakePayment(request);

        using (new AssertionScope())
        {
            result.Status.Should().Be(PaymentStatus.Authorized);
        }
    }

    [Fact]
    public async Task MakePayment_ValidRequestUnauthorisedResponse_ReturnsPostPaymentResponseWithDeclinedStatus()
    {
        var mockPaymentClient = new Mock<IPaymentClient>();
        mockPaymentClient.Setup(x => x.ProcessPayment(It.IsAny<PostPaymentRequest>()))
            .ReturnsAsync(new ClientResponse
            {
                Authorized = false
            });

        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .Build();

        var paymentService = new PaymentService(new PaymentsRepository(), mockPaymentClient.Object);

        var result = await paymentService.MakePayment(request);

        using (new AssertionScope())
        {
            result.Status.Should().Be(PaymentStatus.Declined);
        }
    }

    [Fact]
    public async Task MakePayment_ValidRequestBankClientException_ReturnsPostPaymentResponseWithRejectedStatus()
    {
        var mockPaymentClient = new Mock<IPaymentClient>();
        mockPaymentClient.Setup(x => x.ProcessPayment(It.IsAny<PostPaymentRequest>()))
            .ThrowsAsync(new HttpRequestException());

        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .Build();

        var paymentService = new PaymentService(new PaymentsRepository(), mockPaymentClient.Object);

        var result = await paymentService.MakePayment(request);

        using (new AssertionScope())
        {
            result.Status.Should().Be(PaymentStatus.Rejected);
        }
    }

    [Fact]
    public async Task MakePayment_ValidRequest_RequestIsAddedToRepository()
    {
        var mockPaymentClient = new Mock<IPaymentClient>();
        var paymentRepository = new PaymentsRepository();
        mockPaymentClient.Setup(x => x.ProcessPayment(It.IsAny<PostPaymentRequest>()))
            .ReturnsAsync(new ClientResponse
            {
                Authorized = true
            });

        var paymentService = new PaymentService(paymentRepository, mockPaymentClient.Object);

        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .Build();

        var result = await paymentService.MakePayment(request);

        var repositoryItem = paymentRepository.Get(result.Id);

        using (new AssertionScope())
        {
            repositoryItem.Should().NotBeNull();
        }
    }

    [Fact]
    public async Task MakePayment_ValidRequestRejectedByBank_RequestIsAddedToRepository()
    {
        var mockPaymentClient = new Mock<IPaymentClient>();

        var paymentRepository = new PaymentsRepository();

        mockPaymentClient.Setup(x => x.ProcessPayment(It.IsAny<PostPaymentRequest>()))
            .ThrowsAsync(new HttpRequestException());

        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .Build();

        var paymentService = new PaymentService(paymentRepository, mockPaymentClient.Object);

        var result = await paymentService.MakePayment(request);

        var repositoryItem = paymentRepository.Get(result.Id);

        using (new AssertionScope())
        {
            repositoryItem.Should().NotBeNull();
        }
    }

    [Fact]
    public async Task MakePayment_InitialValidationFails_ValidationExceptionIsThrown()
    {
        var request = PostPaymentRequestBuilder.CreateDefaultValid()
            .WithCardNumber("Invalid")
            .Build();

        var paymentService = new PaymentService(new PaymentsRepository(), Mock.Of<IPaymentClient>());

        await Assert.ThrowsAsync<ValidationException>(() => paymentService.MakePayment(request));
    }
}
