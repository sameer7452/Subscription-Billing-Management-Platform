using SubscriptionBilling.Business;
using SubscriptionBilling.Entities;

namespace SubscriptionBilling.API;

public sealed class RenewalWorker(
    IServiceScopeFactory scopes,
    ILogger<RenewalWorker> logger) : BackgroundService
{
    private static readonly TimeSpan ScanInterval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Run once immediately on startup, then repeat hourly.
        do
        {
            await ProcessBillingCycleAsync(stoppingToken);

            try
            {
                await Task.Delay(ScanInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
        while (!stoppingToken.IsCancellationRequested);
    }

    private async Task ProcessBillingCycleAsync(CancellationToken ct)
    {
        try
        {
            using var scope = scopes.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IBillingRepository>();
            var subscriptionService = scope.ServiceProvider.GetRequiredService<ISubscriptionService>();

            await MarkOverdueInvoicesAsync(repository, ct);

            var dueSubscriptionIds = await repository.GetDueSubscriptionIdsAsync(DateTime.UtcNow, ct);
            foreach (var subscriptionId in dueSubscriptionIds)
            {
                try
                {
                    await subscriptionService.RenewAsync(subscriptionId, ct);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Renewal invoice generation failed for subscription {SubscriptionId}.",
                        subscriptionId);
                }
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "The scheduled billing cycle failed.");
        }
    }

    private static async Task MarkOverdueInvoicesAsync(IBillingRepository repository, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var invoices = await repository.GetInvoicesAsync(ct);

        foreach (var invoice in invoices)
        {
            if (invoice.Status != InvoiceStatus.Pending || invoice.DueUtc >= now)
                continue;

            invoice.Status = InvoiceStatus.Overdue;

            var subscription = await repository.GetSubscriptionAsync(invoice.SubscriptionId, ct);
            if (subscription is not null && subscription.Status != SubscriptionStatus.Cancelled)
            {
                subscription.Status = SubscriptionStatus.Cancelled;
                subscription.CancelledUtc = now;
            }
        }

        await repository.SaveChangesAsync(ct);
    }
}
