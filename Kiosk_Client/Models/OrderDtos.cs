namespace Kiosk_Client.Models;

public record CreateOrderItemRequest(int MenuId, int Quantity);

public record CreateOrderRequest(bool IsTakeout, string BellNo, List<CreateOrderItemRequest> Items);

public record OrderItemDto(int MenuId, string MenuName, int UnitPrice, int Quantity);

public record OrderDto(
    int Id,
    int OrderNo,
    string BellNo,
    bool IsTakeout,
    int TotalAmount,
    string Status,
    DateTime CreatedAt,
    List<OrderItemDto> Items);

public record ProblemDto(string? Detail);

public record OrderResult(bool IsSuccess, OrderDto? Order, string? ErrorMessage);
