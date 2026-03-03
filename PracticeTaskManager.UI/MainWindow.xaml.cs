using PracticeTaskManager.UI.ViewModels;
using System.Windows;

namespace PracticeTaskManager.UI;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;

        Loaded += async (_, _) => await vm.LoadAsync();
    }
}