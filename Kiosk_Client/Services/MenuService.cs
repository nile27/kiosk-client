using Kiosk_Client.Models;

namespace Kiosk_Client.Services;

public class MenuService : IMenuService
{
    private static readonly List<CategoryDto> Categories = new()
    {
        new CategoryDto(1, "커피"),
        new CategoryDto(2, "논커피"),
        new CategoryDto(3, "티"),
        new CategoryDto(4, "디저트"),
    };

    private static readonly List<MenuDto> Menus = new()
    {
        new MenuDto(1, 1, "아메리카노", 3000, null, false),
        new MenuDto(2, 1, "카페라떼", 3500, null, false),
        new MenuDto(3, 1, "바닐라라떼", 4000, null, false),
        new MenuDto(4, 1, "카푸치노", 3800, null, false),
        new MenuDto(5, 1, "콜드브루", 4000, null, false),
        new MenuDto(6, 1, "에스프레소", 2500, null, false),
        new MenuDto(7, 2, "초코라떼", 4000, null, false),
        new MenuDto(8, 2, "녹차라떼", 4000, null, false),
        new MenuDto(9, 2, "딸기라떼", 4500, null, true),
        new MenuDto(10, 3, "얼그레이", 3500, null, false),
        new MenuDto(11, 3, "캐모마일", 3500, null, false),
        new MenuDto(12, 3, "유자차", 4000, null, false),
        new MenuDto(13, 4, "치즈케이크", 5500, null, false),
        new MenuDto(14, 4, "크루아상", 3500, null, true),
        new MenuDto(15, 4, "쿠키", 2500, null, false),
    };

    // 카테고리 목록 조회 함수
    public Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync()
    {
        return Task.FromResult<IReadOnlyList<CategoryDto>>(Categories);
    }

    // 메뉴 목록 조회 함수
    public Task<IReadOnlyList<MenuDto>> GetMenusAsync()
    {
        return Task.FromResult<IReadOnlyList<MenuDto>>(Menus);
    }
}