using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kiosk_Client.Models;

namespace Kiosk_Client.ViewModels;

public partial class DoneViewModel : ObservableObject
{
    private const int ReturnSeconds = 10;

    private readonly MainViewModel _main;
    private readonly DispatcherTimer _timer;

    public int OrderNo { get; }

    public string BellNo { get; }

    public string OrderTypeText { get; }

    public int TotalPrice { get; }

    [ObservableProperty]
    private int secondsLeft = ReturnSeconds;

    // 생성 함수 (서버 주문 정보 복사, 자동 복귀 타이머 시작)
    public DoneViewModel(MainViewModel main, OrderDto order)
    {
        _main = main;
        OrderNo = order.OrderNo;
        BellNo = order.BellNo;
        OrderTypeText = order.IsTakeout ? "포장" : "매장 식사";
        TotalPrice = order.TotalAmount;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTick;
        _timer.Start();
    }

    // 1초마다 남은 시간 줄이기 함수
    private void OnTick(object? sender, EventArgs e)
    {
        SecondsLeft--;
        if (SecondsLeft <= 0)
        {
            GoHome();
        }
    }

    // 처음 화면으로 가기 함수 (타이머 정지)
    [RelayCommand]
    private void GoHome()
    {
        _timer.Stop();
        _main.GoToStart();
    }
}
