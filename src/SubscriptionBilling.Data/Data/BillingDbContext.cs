using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Data;
public sealed class BillingDbContext(DbContextOptions<BillingDbContext> options):DbContext(options) {
 public DbSet<Customer> Customers=>Set<Customer>(); public DbSet<Plan> Plans=>Set<Plan>(); public DbSet<Subscription> Subscriptions=>Set<Subscription>(); public DbSet<Invoice> Invoices=>Set<Invoice>(); public DbSet<Payment> Payments=>Set<Payment>();
 protected override void OnModelCreating(ModelBuilder b) { b.Entity<Customer>().HasIndex(x=>x.Email).IsUnique();b.Entity<Plan>().Property(x=>x.Price).HasPrecision(18,2);b.Entity<Invoice>().Property(x=>x.Amount).HasPrecision(18,2);b.Entity<Payment>().Property(x=>x.Amount).HasPrecision(18,2);b.Entity<Payment>().HasIndex(x=>x.IdempotencyKey).IsUnique();b.Entity<Subscription>().HasOne(x=>x.Customer).WithMany(x=>x.Subscriptions).HasForeignKey(x=>x.CustomerId);b.Entity<Subscription>().HasOne(x=>x.Plan).WithMany().HasForeignKey(x=>x.PlanId);b.Entity<Invoice>().HasOne(x=>x.Subscription).WithMany().HasForeignKey(x=>x.SubscriptionId);b.Entity<Payment>().HasOne(x=>x.Invoice).WithMany().HasForeignKey(x=>x.InvoiceId); }
}
