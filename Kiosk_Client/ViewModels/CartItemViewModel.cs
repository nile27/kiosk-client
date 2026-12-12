using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kiosk_Client.Models;

namespace Kiosk_Client.ViewModels;

public partial class CartItemViewModel : ObservableObject
{
    private readonly OrderSession _session;

    public MenuDto Menu { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    private int quantity = 1;

    public int LineTotal => Menu.Price * Quantity;

    // 생성 함수
    public CartItemViewModel(MenuDto menu, OrderSession session)
    {
        Menu = menu;
        _session = session;
    }

    // 수량 증가 함수
    [RelayCommand]
    private void Increase()
    {
        Quantity++;
        _session.RefreshTotals();
    }

    // 수량 감소 함수 (1개면 장바구니에서 뺌)
    [RelayCommand]
    private void Decrease()
    {
        if (Quantity <= 1)
        {
            _session.Remove(this);
            return;
        }

        Quantity--;
        _session.RefreshTotals();
    }
}