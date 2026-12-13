
using CommunityToolkit.Mvvm.ComponentModel;
using Kiosk_Client.Services;

namespace Kiosk_Client.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IMenuService _menuService = new MenuService();

    private int _nextOrderNo = 101;

    public OrderSession Session { get; } = new();

    [ObservableProperty]
    private object? currentView;

    // 생성 함수 (첫 화면은 시작 화면)
    public MainViewModel()
    {
        GoToStart();
    }

    // 시작 화면 이동 함수 (주문 정보 초기화)
    public void GoToStart()
    {
        Session.Reset();
        CurrentView = new StartViewModel(this);
    }

    // 주문 시작 함수 (매장/포장 저장 후 메뉴로)
    public void StartOrder(bool takeout)
    {
        Session.IsTakeout = takeout;
        GoToMenu();
    }

    // 메뉴 화면 이동 함수
    public void GoToMenu()
    {
        CurrentView = new MenuViewModel(this, _menuService);
    }

    // 진동벨 화면 이동 함수
    public void GoToBell()
    {
        CurrentView = new BellViewModel(this);
    }

    // 주문 완료 함수 (임시 주문번호 발급 후 완료 화면으로)
    public void CompleteOrder()
    {
        var orderNo = _nextOrderNo++;
        CurrentView = new DoneViewModel(this, orderNo, Session);
    }
}
