using System.Net.Http;
using System.Net.Http.Json;
using Kiosk_Client.Models;

namespace Kiosk_Client.Services;

public class ApiMenuService : IMenuService
{
    private readonly HttpClient _http;

    // 생성 함수
    public ApiMenuService(HttpClient http)
    {
        _http = http;
    }

    // 카테고리 목록 조회 함수 (GET api/categories)
    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync()
    {
        var result = await _http.GetFromJsonAsync<List<CategoryDto>>("api/categories");
        return result ?? new List<CategoryDto>();
    }

    // 메뉴 목록 조회 함수 (GET api/menus)
    public async Task<IReadOnlyList<MenuDto>> GetMenusAsync()
    {
        var result = await _http.GetFromJsonAsync<List<MenuDto>>("api/menus");
        return result ?? new List<MenuDto>();
    }
}
