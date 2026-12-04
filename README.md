# Subscription Billing Management Platform

A .NET 8-based subscription and billing management platform designed to manage customers, subscription plans, recurring billing, invoices, and payment records.

## Features

- Customer management
- Subscription plan creation and management
- Subscription creation and cancellation
- Monthly and yearly billing cycles
- Automated invoice generation for expired subscriptions
- Subscription status management
- Payment recording through a simulated payment provider
- Payment history tracking
- Overdue invoice detection
- Automatic subscription cancellation when invoices remain unpaid past their due date

## Architecture

The solution follows a layered architecture with separate projects:

- **SubscriptionBilling.API** – REST API and background renewal processing
- **SubscriptionBilling.Business** – Business logic and service layer
- **SubscriptionBilling.Data** – Data access and repositories
- **SubscriptionBilling.Entities** – Entities and shared models
- **SubscriptionBilling.Tests** – Automated tests
- **SubscriptionBilling.Web** – ASP.NET Core MVC admin interface

## Billing Workflow

1. An administrator creates customers and subscription plans.
2. A subscription is created with a monthly or yearly billing cycle.
3. When the subscription period expires, the background worker generates a pending invoice.
4. The subscription moves to PastDue until payment is recorded.
5. An administrator records the payment.
6. On successful payment, the invoice is marked Paid and the subscription period is renewed.
7. If the invoice passes its due date without payment, it is marked Overdue and the subscription is cancelled.

## Technology Stack

- C#
- .NET 8
- ASP.NET Core Web API
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- HTML, CSS, JavaScript
- xUnit

## Important Notes

- Payment processing is simulated; no real payment gateway is integrated.
- Payments are recorded by an administrator.
- The application is intended as an administrative subscription management system.

## Future Improvements

- Authentication and role-based authorization
- Entity Framework Core migrations
- Enhanced reporting and dashboards
- Additional automated test coverage
- Deployment to Azure

## User Interface

### Overview
![Overview](screenshots/overview.png)

### Subscription Plans
![Plans](screenshots/plans.png)

### Subscriptions
![Subscriptions](screenshots/subscriptions.png)

### Invoices
![Invoices](screenshots/invoices.png)

### Payment History
![Payments](screenshots/payments.png)
