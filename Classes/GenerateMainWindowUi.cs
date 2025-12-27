using System;
using Avalonia.Controls;

namespace TodoList.Classes;

public class GenerateMainWindowUi
{
    private MainWindow? _window;
    public void Create(MainWindow window)
    {
        _window = window;
        _window.grid.Children.Add(CreateMenu());
        _window.grid.Children.Add(CreateListbox());
    }

    private Menu CreateMenu()
    {
        Menu menu = new Menu();
        if (_window != null)
        {
            menu.Width = _window.Width;
            menu.Height = 20;
            menu.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
            menu.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
            menu.Margin = new Avalonia.Thickness(0,0,0,0);

            MenuItem newJob = new MenuItem();
            newJob.Header = "Create New Job";
            newJob.Click += _window.btnTest_Clicked;

            menu.Items.Add(newJob);
        }
        return menu;
    }

    private ListBox CreateListbox()
    {
        ListBox listBox = new ListBox();
        if (_window != null)
        {
            listBox.Name = "lbJobs";
            listBox.Width = _window.Width;
            listBox.Height = _window.Height - 30;
            listBox.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
            listBox.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
            listBox.Margin = new Avalonia.Thickness(0,30,0,0);
        }
        return listBox;
    }
}
