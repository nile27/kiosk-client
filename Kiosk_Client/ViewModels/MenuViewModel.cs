using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Kiosk_Client.ViewModels;

public partial class MenuViewModel : ObservableObject
{
    private readonly MainViewModel _main;

    // 생성 함수
    public MenuViewModel(MainViewModel main)
    {
        _main = main;
    }

    // 처음 화면으로 돌아가기 함수
    [RelayCommand]
    private void GoBack()
    {
        _main.GoToStart();
    }
}