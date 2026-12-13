using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Kiosk_Client.Models;

namespace Kiosk_Client.ViewModels;

public partial class OrderSession : ObservableObject
{
    public ObservableCollection<CartItemViewModel> Cart { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OrderTypeText))]
    private bool isTakeout;

    public string OrderTypeText => IsTakeout ? "포장" : "매장 식사";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasBellNo))]
    private string bellNo = "";

    public bool HasBellNo => BellNo.Length > 0;

    public int TotalCount => Cart.Sum(c => c.Quantity);

    public int TotalPrice => Cart.Sum(c => c.LineTotal);

    public bool HasItems => Cart.Count > 0;

    // 메뉴 담기 함수 (이미 있으면 수량 +1)
    public void Add(MenuDto menu)
    {
        var existing = Cart.FirstOrDefault(c => c.Menu.Id == menu.Id);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            Cart.Add(new CartItemViewModel(menu, this));
        }

        RefreshTotals();
    }

    // 장바구니 항목 빼기 함수
    public void Remove(CartItemViewModel item)
    {
        Cart.Remove(item);
        RefreshTotals();
    }

    // 장바구니 비우기 함수
    public void ClearCart()
    {
        Cart.Clear();
        RefreshTotals();
    }

    // 주문 정보 초기화 함수
    public void Reset()
    {
        ClearCart();
        IsTakeout = false;
        BellNo = "";
    }

    // 합계 변경 알림 함수
    public void RefreshTotals()
    {
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(TotalPrice));
        OnPropertyChanged(nameof(HasItems));
    }
}