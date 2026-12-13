using System.Windows;
using System.Windows.Input;
using Kiosk_Client.ViewModels;

namespace Kiosk_Client;

public partial class MainWindow : Window
{
    // 생성 함수
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    // 화면 입력 시 무입력 타이머 초기화 함수
    private void OnAnyInput(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainViewModel main)
        {
            main.ResetIdle();
        }
    }
}
