using Avalonia.Controls;
using Avalonia.Interactivity;
using TodoList.Windows;

namespace TodoList;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void btnTest_Clicked(object sender, RoutedEventArgs e)
    {
        JobWindow jobWindow = new JobWindow();
        jobWindow.Show();
    }
}