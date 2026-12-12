using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Kiosk_Client.ViewModels;

public partial class StartViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    // 생성 함수
    public StartViewModel(MainViewModel main)
    {
        _main = main;
    }

    // 주문 시작 함수
    [RelayCommand]
    private void StartOrder()
    {
        _main.GoToMenu();
    }
}