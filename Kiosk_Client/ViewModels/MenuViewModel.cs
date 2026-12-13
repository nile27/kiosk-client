using System.Collections.ObjectModel;
using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kiosk_Client.Models;
using Kiosk_Client.Services;

namespace Kiosk_Client.ViewModels;

public partial class MenuViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly IMenuService _menuService;
    private List<MenuDto> _allMenus = new();

    public OrderSession Session => _main.Session;

    public ObservableCollection<CategoryItemViewModel> Categories { get; } = new();

    public ObservableCollection<MenuDto> Menus { get; } = new();

    // 생성 함수 (만들어지면 메뉴 불러오기 시작)
    public MenuViewModel(MainViewModel main, IMenuService menuService)
    {
        _main = main;
        _menuService = menuService;
        _ = LoadAsync();
    }

    // 메뉴 데이터 불러오기 함수 (실패 시 처음 화면으로)
    private async Task LoadAsync()
    {
        IReadOnlyList<CategoryDto> categories;
        try
        {
            categories = await _menuService.GetCategoriesAsync();
            _allMenus = (await _menuService.GetMenusAsync()).ToList();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _main.GoToStart();
            _main.ShowToast("메뉴를 불러오지 못했어요. 잠시 후 다시 시도해 주세요");
            return;
        }

        foreach (var category in categories)
        {
            Categories.Add(new CategoryItemViewModel(category));
        }

        if (Categories.Count > 0)
        {
            SelectCategory(Categories[0]);
        }
    }

    // 카테고리 선택 함수 (선택 표시 후 해당 메뉴만 보여줌)
    [RelayCommand]
    private void SelectCategory(CategoryItemViewModel category)
    {
        foreach (var c in Categories)
        {
            c.IsSelected = c == category;
        }

        Menus.Clear();
        foreach (var menu in _allMenus.Where(m => m.CategoryId == category.Category.Id))
        {
            Menus.Add(menu);
        }
    }

    // 장바구니 담기 함수 (품절이면 무시)
    [RelayCommand]
    private void AddToCart(MenuDto menu)
    {
        if (menu.IsSoldOut)
        {
            _main.ShowToast("품절된 메뉴예요");
            return;
        }

        Session.Add(menu);
    }

    // 장바구니 비우기 함수
    [RelayCommand]
    private void ClearCart()
    {
        Session.ClearCart();
    }

    // 주문하기 함수 (진동벨 번호 화면으로)
    [RelayCommand]
    private void Order()
    {
        if (!Session.HasItems)
        {
            return;
        }

        _main.GoToBell();
    }

    // 처음 화면으로 돌아가기 함수
    [RelayCommand]
    private void GoBack()
    {
        _main.GoToStart();
    }
}