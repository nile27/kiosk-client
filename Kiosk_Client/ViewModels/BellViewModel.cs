using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Kiosk_Client.ViewModels;

public partial class BellViewModel : ObservableObject
{
    private const int MaxLength = 3;

    private readonly MainViewModel _main;

    public OrderSession Session => _main.Session;

    // 생성 함수
    public BellViewModel(MainViewModel main)
    {
        _main = main;
    }

    // 번호 입력 함수 (최대 3자리)
    [RelayCommand]
    private void InputDigit(string digit)
    {
        if (Session.BellNo.Length >= MaxLength)
        {
            _main.ShowToast("번호는 3자리까지 입력할 수 있어요");
            return;
        }

        Session.BellNo += digit;
    }

    // 한 글자 지우기 함수
    [RelayCommand]
    private void Backspace()
    {
        if (Session.BellNo.Length == 0)
        {
            return;
        }

        Session.BellNo = Session.BellNo[..^1];
    }

    // 번호 전체 지우기 함수
    [RelayCommand]
    private void ClearInput()
    {
        Session.BellNo = "";
    }

    // 메뉴 화면으로 돌아가기 함수
    [RelayCommand]
    private void GoBack()
    {
        _main.GoToMenu();
    }

    // 주문 완료 함수
    [RelayCommand]
    private void Complete()
    {
        if (!Session.HasBellNo)
        {
            return;
        }

        _main.CompleteOrder();
    }
}
