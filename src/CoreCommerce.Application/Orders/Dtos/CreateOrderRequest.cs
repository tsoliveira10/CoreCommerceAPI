namespace CoreCommerce.Application.Orders.Dtos
{
    public sealed record CreateOrderRequest(
    Guid CustomerId,
    List<CreateOrderItemRequest> Items
    );

    public sealed record CreateOrderItemRequest(
        Guid ProductId,
        int Quantity
    );
}
