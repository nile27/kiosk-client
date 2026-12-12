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

    // 매장 식사 선택 함수
    [RelayCommand]
    private void StartDineIn()
    {
        _main.StartOrder(false);
    }

    // 포장 선택 함수
    [RelayCommand]
    private void StartTakeout()
    {
        _main.StartOrder(true);
    }
}