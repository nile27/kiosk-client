using CommunityToolkit.Mvvm.ComponentModel;
using Kiosk_Client.Models;

namespace Kiosk_Client.ViewModels;

public partial class CategoryItemViewModel : ObservableObject
{
    public CategoryDto Category { get; }

    [ObservableProperty]
    private bool isSelected;

    // 생성 함수
    public CategoryItemViewModel(CategoryDto category)
    {
        Category = category;
    }
}