using Kiosk_Client.Models;

namespace Kiosk_Client.Services;

public interface IMenuService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync();
    Task<IReadOnlyList<MenuDto>> GetMenusAsync();
}