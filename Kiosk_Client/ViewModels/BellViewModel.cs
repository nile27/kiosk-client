using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kiosk_Client.Models;
using Kiosk_Client.Services;

namespace Kiosk_Client.ViewModels;

public partial class BellViewModel : ObservableObject
{
    private const int MaxLength = 3;

    private readonly MainViewModel _main;
    private readonly IOrderService _orderService;

    public OrderSession Session => _main.Session;

    // 생성 함수
    public BellViewModel(MainViewModel main, IOrderService orderService)
    {
        _main = main;
        _orderService = orderService;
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

    // 주문 완료 함수 (서버에 주문 등록 후 완료 화면으로)
    [RelayCommand]
    private async Task Complete()
    {
        if (!Session.HasBellNo || !Session.HasItems)
        {
            return;
        }

        var request = new CreateOrderRequest(
            Session.IsTakeout,
            Session.BellNo,
            Session.Cart.Select(c => new CreateOrderItemRequest(c.Menu.Id, c.Quantity)).ToList());

        try
        {
            var result = await _orderService.CreateAsync(request);
            if (!result.IsSuccess || result.Order == null)
            {
                _main.ShowToast(result.ErrorMessage ?? "주문에 실패했어요");
                return;
            }

            _main.CompleteOrder(result.Order);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _main.ShowToast("주문을 보내지 못했어요. 잠시 후 다시 시도해 주세요");
        }
    }
}
