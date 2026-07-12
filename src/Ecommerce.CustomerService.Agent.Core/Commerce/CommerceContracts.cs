namespace Ecommerce.CustomerService.Agent.Core.Commerce;

public interface ICommerceConnector
{
    Task<CustomerProfile> GetCustomerProfileAsync(
        string tenantId,
        string customerId,
        CancellationToken cancellationToken);

    Task<OrderStatus> GetOrderStatusAsync(
        string tenantId,
        string customerId,
        string orderNumber,
        CancellationToken cancellationToken);

    Task<ReturnEligibility> GetReturnEligibilityAsync(
        string tenantId,
        string customerId,
        string orderNumber,
        CancellationToken cancellationToken);
}

public sealed record CustomerProfile(
    string CustomerId,
    string Email,
    string DisplayName,
    string Tier);

public sealed record OrderStatus(
    string CustomerId,
    string OrderNumber,
    string Status,
    string Carrier,
    string TrackingNumber,
    DateOnly EstimatedDeliveryDate);

public sealed record ReturnEligibility(
    string CustomerId,
    string OrderNumber,
    bool IsEligible,
    string Reason,
    DateOnly ReturnWindowEndsOn);

public sealed class DemoCommerceConnector : ICommerceConnector
{
    private static readonly CustomerProfile DemoCustomer = new(
        CustomerId: "cus-1001",
        Email: "alex@example.test",
        DisplayName: "Alex Morgan",
        Tier: "Gold");

    private static readonly OrderStatus DemoOrder = new(
        CustomerId: "cus-1001",
        OrderNumber: "ORD-1001",
        Status: "In transit",
        Carrier: "Contoso Express",
        TrackingNumber: "1Z999DEMO",
        EstimatedDeliveryDate: DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(2)));

    public Task<CustomerProfile> GetCustomerProfileAsync(
        string tenantId,
        string customerId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(DemoCustomer with { CustomerId = customerId });
    }

    public Task<OrderStatus> GetOrderStatusAsync(
        string tenantId,
        string customerId,
        string orderNumber,
        CancellationToken cancellationToken)
    {
        var order = DemoOrder with { CustomerId = customerId, OrderNumber = orderNumber };
        return Task.FromResult(order);
    }

    public Task<ReturnEligibility> GetReturnEligibilityAsync(
        string tenantId,
        string customerId,
        string orderNumber,
        CancellationToken cancellationToken)
    {
        var eligibility = new ReturnEligibility(
            CustomerId: customerId,
            OrderNumber: orderNumber,
            IsEligible: true,
            Reason: "The order is inside the standard 30-day return window.",
            ReturnWindowEndsOn: DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(14)));

        return Task.FromResult(eligibility);
    }
}
