using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.API;
using SubscriptionBilling.Business;
using SubscriptionBilling.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing connection string: DefaultConnection.");

builder.Services.AddDbContext<BillingDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<EfBillingRepository>();
builder.Services.AddScoped<ICustomerRepository>(services => services.GetRequiredService<EfBillingRepository>());
builder.Services.AddScoped<IPlanRepository>(services => services.GetRequiredService<EfBillingRepository>());
builder.Services.AddScoped<IBillingRepository>(services => services.GetRequiredService<EfBillingRepository>());
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<PlanService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddSingleton<IPaymentGateway, SimulatedPaymentGateway>();
builder.Services.AddHostedService<RenewalWorker>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Creates the local demo schema when the database is empty. Migrations are recommended before production use.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
    await db.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/", () => Results.Ok(new { application = "Subscription Billing API", status = "running" }));
app.Run();
