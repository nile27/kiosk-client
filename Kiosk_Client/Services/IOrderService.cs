using Kiosk_Client.Models;

namespace Kiosk_Client.Services;

public interface IOrderService
{
    Task<OrderResult> CreateAsync(CreateOrderRequest request);
}
