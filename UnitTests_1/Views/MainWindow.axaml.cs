using Avalonia.Controls;
using UnitTests_1.Models;

namespace UnitTests_1.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        StaticFields.oldWindow = this;
    }
}