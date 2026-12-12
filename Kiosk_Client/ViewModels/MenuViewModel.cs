using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kiosk_Client.Services;

namespace Kiosk_Client.ViewModels;

public partial class MenuViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly IMenuService _menuService;

    public string OrderTypeText => _main.IsTakeout ? "포장" : "매장 식사";

    [ObservableProperty]
    private string loadText = "불러오는 중...";

    // 생성 함수 (만들어지면 메뉴 불러오기 시작)
    public MenuViewModel(MainViewModel main, IMenuService menuService)
    {
        _main = main;
        _menuService = menuService;
        _ = LoadAsync();
    }

    // 메뉴 데이터 불러오기 함수
    private async Task LoadAsync()
    {
        var categories = await _menuService.GetCategoriesAsync();
        var menus = await _menuService.GetMenusAsync();
        LoadText = $"카테고리 {categories.Count}개, 메뉴 {menus.Count}개";
    }

    // 처음 화면으로 돌아가기 함수
    [RelayCommand]
    private void GoBack()
    {
        _main.GoToStart();
    }
}