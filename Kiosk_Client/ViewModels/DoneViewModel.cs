using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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

    // 생성 함수 (주문 정보 복사, 자동 복귀 타이머 시작)
    public DoneViewModel(MainViewModel main, int orderNo, OrderSession session)
    {
        _main = main;
        OrderNo = orderNo;
        BellNo = session.BellNo;
        OrderTypeText = session.OrderTypeText;
        TotalPrice = session.TotalPrice;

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
