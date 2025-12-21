using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using UnitTests_1.ViewModels;

namespace UnitTests_1.Views;

public partial class SecondWindow : Window
{    
    SecondWindowViewModel vm =  new SecondWindowViewModel();
    public SecondWindow()
    {
       
        InitializeComponent();
        DataContext = vm;
    }
}