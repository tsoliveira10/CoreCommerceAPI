namespace CoreCommerce.Application.Orders.Dtos
{
    public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    DateTimeOffset CreatedAt,
    List<OrderItemResponse> Items
    );

    public sealed record OrderItemResponse(
        Guid ProductId,
        int Quantity,
        decimal UnitPrice,
        decimal Total
    );
}
