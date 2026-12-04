using SubscriptionBilling.Business;
using SubscriptionBilling.Entities;
using Xunit;

namespace SubscriptionBilling.Tests.Services;

public sealed class PaymentServiceTests
{
    [Fact]
    public async Task PayAsync_WhenRenewalPaymentSucceeds_MarksInvoicePaidAndAdvancesMonthlyPeriod()
    {
        var subscription = TestData.CreateSubscription(
            status: SubscriptionStatus.PastDue,
            periodEnd: new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc));
        subscription.Plan!.Interval = BillingInterval.Monthly;
        var invoice = TestData.CreateInvoice(subscription, isRenewal: true);
        var repo = new FakeBillingRepository { Invoice = invoice };
        var gateway = new FakePaymentGateway(approved: true);
        var service = new PaymentService(repo, gateway);

        var payment = await service.PayAsync(invoice.Id, "test-key-1", CancellationToken.None);

        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
        Assert.Equal(InvoiceStatus.Paid, invoice.Status);
        Assert.Equal(SubscriptionStatus.Active, subscription.Status);
        Assert.Equal(new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc),
            subscription.CurrentPeriodEndUtc);
        Assert.Equal(new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            subscription.CurrentPeriodStartUtc);
        Assert.Same(payment, repo.AddedPayment);
        Assert.Equal(1, gateway.CallCount);
    }

    [Fact]
    public async Task PayAsync_WhenRenewalPaymentSucceeds_AdvancesYearlyPeriod()
    {
        var subscription = TestData.CreateSubscription(
            status: SubscriptionStatus.PastDue,
            periodEnd: new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));
        subscription.Plan!.Interval = BillingInterval.Yearly;
        var invoice = TestData.CreateInvoice(subscription, isRenewal: true);
        var repo = new FakeBillingRepository { Invoice = invoice };
        var service = new PaymentService(repo, new FakePaymentGateway(approved: true));

        await service.PayAsync(invoice.Id, "test-key-yearly", CancellationToken.None);

        Assert.Equal(new DateTime(2027, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            subscription.CurrentPeriodEndUtc);
        Assert.Equal(SubscriptionStatus.Active, subscription.Status);
    }

    [Fact]
    public async Task PayAsync_WhenPaymentFails_LeavesInvoicePendingAndSubscriptionPastDue()
    {
        var subscription = TestData.CreateSubscription(
            status: SubscriptionStatus.PastDue,
            periodEnd: DateTime.UtcNow.AddDays(-1));
        var invoice = TestData.CreateInvoice(subscription, isRenewal: true);
        var repo = new FakeBillingRepository { Invoice = invoice };
        var gateway = new FakePaymentGateway(approved: false);
        var service = new PaymentService(repo, gateway);

        var payment = await service.PayAsync(invoice.Id, "test-key-fail", CancellationToken.None);

        Assert.Equal(PaymentStatus.Failed, payment.Status);
        Assert.Equal(InvoiceStatus.Pending, invoice.Status);
        Assert.Equal(SubscriptionStatus.PastDue, subscription.Status);
        Assert.Equal(1, repo.AddPaymentCalls);
        Assert.Equal(1, gateway.CallCount);
    }

    [Fact]
    public async Task PayAsync_WhenIdempotencyKeyIsReused_ReturnsExistingPaymentWithoutChargingAgain()
    {
        var invoiceId = Guid.NewGuid();
        var existing = new Payment
        {
            InvoiceId = invoiceId,
            IdempotencyKey = "same-key",
            Status = PaymentStatus.Succeeded
        };
        var repo = new FakeBillingRepository { ExistingPayment = existing };
        var gateway = new FakePaymentGateway(approved: true);
        var service = new PaymentService(repo, gateway);

        var result = await service.PayAsync(invoiceId, "same-key", CancellationToken.None);

        Assert.Same(existing, result);
        Assert.Equal(0, gateway.CallCount);
        Assert.Equal(0, repo.AddPaymentCalls);
    }

    [Fact]
    public async Task PayAsync_WhenIdempotencyKeyIsUsedForAnotherInvoice_Throws()
    {
        var repo = new FakeBillingRepository
        {
            ExistingPayment = new Payment
            {
                InvoiceId = Guid.NewGuid(),
                IdempotencyKey = "reused-key"
            }
        };
        var service = new PaymentService(repo, new FakePaymentGateway(approved: true));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.PayAsync(Guid.NewGuid(), "reused-key", CancellationToken.None));
    }

    [Fact]
    public async Task PayAsync_WhenKeyIsBlank_ThrowsBeforeCallingGateway()
    {
        var gateway = new FakePaymentGateway(approved: true);
        var service = new PaymentService(new FakeBillingRepository(), gateway);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.PayAsync(Guid.NewGuid(), " ", CancellationToken.None));

        Assert.Equal(0, gateway.CallCount);
    }
}
