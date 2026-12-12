using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Kiosk_Client.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string title = "키오스크";

    [ObservableProperty]
    private int clickCount;

    // 클릭 횟수 증가 함수
    [RelayCommand]
    private void IncreaseCount()
    {
        ClickCount++;
    }
}