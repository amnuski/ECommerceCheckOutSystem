namespace EcommerceCheckOut.MVC.Models.DTOs
{
    public record CreateOrderRequest(List<OrderItemRequest> Items);

    public record OrderItemRequest(int ProductId, int Quantity);

    public record OrderResponse(
        int Id,
        string OrderNumber,
        decimal TotalAmount,
        string Status,
        DateTime CreatedAt,
        List<OrderItemResponse> Items
    );

    public record OrderItemResponse(
        int ProductId,
        string ProductName,
        int Quantity,
        decimal UnitPrice,
        decimal TotalPrice
    );
}
