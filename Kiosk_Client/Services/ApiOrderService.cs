using System.Net.Http;
using System.Net.Http.Json;
using Kiosk_Client.Models;

namespace Kiosk_Client.Services;

public class ApiOrderService : IOrderService
{
    private readonly HttpClient _http;

    // 생성 함수
    public ApiOrderService(HttpClient http)
    {
        _http = http;
    }

    // 주문 등록 함수 (POST api/orders, 실패 시 서버가 보낸 이유 전달)
    public async Task<OrderResult> CreateAsync(CreateOrderRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/orders", request);

        if (response.IsSuccessStatusCode)
        {
            var order = await response.Content.ReadFromJsonAsync<OrderDto>();
            return new OrderResult(order != null, order, order == null ? "주문 응답을 읽지 못했어요" : null);
        }

        var problem = await response.Content.ReadFromJsonAsync<ProblemDto>();
        return new OrderResult(false, null, problem?.Detail ?? $"주문에 실패했어요 ({(int)response.StatusCode})");
    }
}
