using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;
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
        StartUp();
    }

    private void StartUp()
    {
        _sql.Configure();
        WindowSetup();
        GenerateMainWindowUi windowUi = new GenerateMainWindowUi();
        windowUi.Create(this);
    }
    private void WindowSetup()
    {
        WindowPosition wp = new WindowPosition();
        WindowSize ws = new WindowSize();
        var Screen = Screens;
        wp = ws.Calculate(Screen);
        Position = new Avalonia.PixelPoint(wp.PosX, wp.PosY);
        this.Width = wp.Width;
        this.Height = wp.Height;
    }

    public void btnTest_Clicked(object? sender, RoutedEventArgs e)
    {
        JobWindow jobWindow = new JobWindow(_job, _sql, "New");
        jobWindow.Show();
    }
}