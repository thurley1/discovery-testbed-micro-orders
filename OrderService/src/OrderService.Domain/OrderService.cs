namespace OrderService.Domain;

public class OrderDomainService
{
    private readonly IOrderRepository _repository;

    public OrderDomainService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<Order> PlaceOrderAsync(Guid customerId, List<OrderItem> items, CancellationToken cancellationToken = default)
    {
        var order = Order.Create(customerId, items);
        await _repository.AddAsync(order, cancellationToken);
        return order;
    }

    public async Task ConfirmOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new InvalidOperationException($"Order {orderId} not found.");
        order.Confirm();
        await _repository.SaveAsync(order, cancellationToken);
    }

    public async Task CancelOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new InvalidOperationException($"Order {orderId} not found.");
        order.Cancel();
        await _repository.SaveAsync(order, cancellationToken);
    }
}
