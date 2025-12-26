using Avalonia.Controls;
using Avalonia.Interactivity;
using TodoList.Classes;
using TodoList.Windows;

namespace TodoList;

public partial class MainWindow : Window
{
    private Sql _sql = new Sql();
    private Job _job = new Job();
    public MainWindow()
    {
        InitializeComponent();
        _sql.Configure();
    }

    private void btnTest_Clicked(object sender, RoutedEventArgs e)
    {
        JobWindow jobWindow = new JobWindow(_job, _sql, "New");
        jobWindow.Show();
    }
}