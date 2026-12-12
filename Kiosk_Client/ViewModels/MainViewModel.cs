using Kiosk_Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Kiosk_Client.ViewModels;

public partial class MainViewModel : ObservableObject
{

    private readonly IMenuService _menuService = new MenuService();

    [ObservableProperty]
    private object? currentView;

    [ObservableProperty]
    private bool isTakeout;

    // 생성 함수 (첫 화면은 시작 화면)
    public MainViewModel()
    {
        GoToStart();
    }

    // 시작 화면 이동 함수 (주문 정보 초기화)
    public void GoToStart()
    {
        IsTakeout = false;
        CurrentView = new StartViewModel(this);
    }

    // 주문 시작 함수 (매장/포장 저장 후 메뉴로)
    public void StartOrder(bool takeout)
    {
        IsTakeout = takeout;
        GoToMenu();
    }

    // 메뉴 화면 이동 함수
    public void GoToMenu()
    {
        CurrentView = new MenuViewModel(this, _menuService);
    }
}