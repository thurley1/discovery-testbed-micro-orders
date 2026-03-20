namespace OrderService.WebApi;

public static class OrderEndpoints
{
    public static RouteGroupBuilder MapOrderEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", (Guid id) =>
        {
            // Stub: fetch order by ID
            return Results.Ok(new { OrderId = id, Status = "Pending" });
        });

        group.MapPost("/", (PlaceOrderRequest request) =>
        {
            // Stub: place a new order
            var orderId = Guid.NewGuid();
            return Results.Created($"/api/orders/{orderId}", new { OrderId = orderId });
        });

        group.MapPost("/{id:guid}/confirm", (Guid id) =>
        {
            // Stub: confirm order
            return Results.Ok(new { OrderId = id, Status = "Confirmed" });
        });

        group.MapPost("/{id:guid}/cancel", (Guid id) =>
        {
            // Stub: cancel order
            return Results.Ok(new { OrderId = id, Status = "Cancelled" });
        });

        group.MapGet("/customer/{customerId:guid}", (Guid customerId) =>
        {
            // Stub: get orders by customer
            return Results.Ok(Array.Empty<object>());
        });

        return group;
    }
}

public record PlaceOrderRequest(Guid CustomerId, List<PlaceOrderItemRequest> Items);
public record PlaceOrderItemRequest(Guid ProductId, int Quantity, decimal UnitPrice);
