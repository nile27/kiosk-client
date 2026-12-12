using CommunityToolkit.Mvvm.ComponentModel;

namespace Kiosk_Client.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private object? currentView;

    // 생성 함수 (첫 화면은 시작 화면)
    public MainViewModel()
    {
        GoToStart();
    }

    // 시작 화면 이동 함수
    public void GoToStart()
    {
        CurrentView = new StartViewModel(this);
    }

    // 메뉴 화면 이동 함수
    public void GoToMenu()
    {
        CurrentView = new MenuViewModel(this);
    }
}
