using System.Net.Http;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Kiosk_Client.Models;
using Kiosk_Client.Services;

namespace Kiosk_Client.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private const string ServerUrl = "http://localhost:5000/";

    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri(ServerUrl),
        Timeout = TimeSpan.FromSeconds(5),
    };

    private readonly IMenuService _menuService = new ApiMenuService(Http);

    private readonly IOrderService _orderService = new ApiOrderService(Http);

    private const int IdleSeconds = 60;

    private readonly DispatcherTimer _idleTimer;
    private readonly DispatcherTimer _toastTimer;

    public OrderSession Session { get; } = new();

    [ObservableProperty]
    private object? currentView;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasToast))]
    private string toastMessage = "";

    public bool HasToast => ToastMessage.Length > 0;

    // 생성 함수 (타이머 준비 후 시작 화면으로)
    public MainViewModel()
    {
        _idleTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(IdleSeconds) };
        _idleTimer.Tick += OnIdle;
        _idleTimer.Start();

        _toastTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _toastTimer.Tick += OnToastTimeout;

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
        CurrentView = new BellViewModel(this, _orderService);
    }

    // 주문 완료 함수 (서버가 준 주문으로 완료 화면 표시)
    public void CompleteOrder(OrderDto order)
    {
        CurrentView = new DoneViewModel(this, order);
    }

    // 입력 시 무입력 타이머 다시 시작 함수
    public void ResetIdle()
    {
        _idleTimer.Stop();
        _idleTimer.Start();
    }

    // 무입력 시간 초과 함수 (메뉴·진동벨 화면이면 처음으로)
    private void OnIdle(object? sender, EventArgs e)
    {
        if (CurrentView is MenuViewModel || CurrentView is BellViewModel)
        {
            GoToStart();
            ShowToast("시간이 지나 처음 화면으로 돌아왔어요");
        }
    }

    // 안내 메시지 표시 함수 (2초 뒤 사라짐)
    public void ShowToast(string message)
    {
        ToastMessage = message;
        _toastTimer.Stop();
        _toastTimer.Start();
    }

    // 안내 메시지 숨기기 함수
    private void OnToastTimeout(object? sender, EventArgs e)
    {
        _toastTimer.Stop();
        ToastMessage = "";
    }
}
