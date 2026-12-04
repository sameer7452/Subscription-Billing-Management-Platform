using SubscriptionBilling.Business;
using SubscriptionBilling.Entities;
using Xunit;

namespace SubscriptionBilling.Tests.Services;

public sealed class SubscriptionServiceTests
{
    [Fact]
    public async Task RenewAsync_WhenSubscriptionIsExpired_CreatesPendingRenewalInvoiceAndMarksPastDue()
    {
        var subscription = TestData.CreateSubscription(
            status: SubscriptionStatus.Active,
            periodEnd: DateTime.UtcNow.AddDays(-1));
        var repo = new FakeBillingRepository { Subscription = subscription };
        var service = new SubscriptionService(new FakeCustomers(), new FakePlans(), repo);

        var invoice = await service.RenewAsync(subscription.Id, CancellationToken.None);

        Assert.Equal(InvoiceStatus.Pending, invoice.Status);
        Assert.True(invoice.IsRenewal);
        Assert.Equal(subscription.Id, invoice.SubscriptionId);
        Assert.Equal(subscription.Plan!.Price, invoice.Amount);
        Assert.Equal(subscription.Plan.Currency, invoice.Currency);
        Assert.Equal(SubscriptionStatus.PastDue, subscription.Status);
        Assert.Same(invoice, repo.AddedInvoice);
        Assert.Equal(1, repo.SaveChangesCalls);
    }

    [Fact]
    public async Task RenewAsync_WhenSubscriptionIsNotDue_ThrowsAndDoesNotCreateInvoice()
    {
        var subscription = TestData.CreateSubscription(
            status: SubscriptionStatus.Active,
            periodEnd: DateTime.UtcNow.AddDays(1));
        var repo = new FakeBillingRepository { Subscription = subscription };
        var service = new SubscriptionService(new FakeCustomers(), new FakePlans(), repo);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RenewAsync(subscription.Id, CancellationToken.None));

        Assert.Null(repo.AddedInvoice);
        Assert.Equal(0, repo.SaveChangesCalls);
        Assert.Equal(SubscriptionStatus.Active, subscription.Status);
    }

    [Fact]
    public async Task RenewAsync_WhenSubscriptionIsNotActive_Throws()
    {
        var subscription = TestData.CreateSubscription(
            status: SubscriptionStatus.PastDue,
            periodEnd: DateTime.UtcNow.AddDays(-1));
        var repo = new FakeBillingRepository { Subscription = subscription };
        var service = new SubscriptionService(new FakeCustomers(), new FakePlans(), repo);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RenewAsync(subscription.Id, CancellationToken.None));
    }
}
