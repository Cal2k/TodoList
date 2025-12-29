using System;
using Avalonia.Controls;
using Avalonia.Media;

namespace TodoList.Classes;

public class GenerateTaskListboxItem
{
    private Task _task = new Task();
    private MainWindow? _window;

    public ListBoxItem Create(Task task, MainWindow window)
    {
        _task = task;
        _window = window;
        ListBoxItem lbi = new ListBoxItem();
        lbi.Padding = new Avalonia.Thickness(0);
        Grid g = grid();
        g.Children.Add(Title());
        g.Children.Add(Complete());
        g.Children.Add(Delete());
        lbi.Content = g;
        return lbi;
    }
    private Grid grid()
    {
        Grid g = new Grid();
        g.Height = 40;
        return g;
    }
    private TextBlock Title()
    {
        TextBlock tb = new TextBlock();
        tb.Text = _task!.task;
        tb.Width = 310;
        tb.Height = 40;
        tb.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
        tb.TextAlignment = TextAlignment.Left;
        tb.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        tb.Margin = new Avalonia.Thickness(5,0,0,0);
        tb.Padding = new Avalonia.Thickness(0);
        tb.TextWrapping = TextWrapping.Wrap;
        return tb;
    }
    private CheckBox Complete()
    {
        CheckBox cb = new CheckBox();
        cb.Tag = _task;
        if (_task.complete != 0)
        {
            cb.IsChecked = true;
        }
        cb.IsCheckedChanged += _window!.CheckBoxChanged;
        cb.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right;
        cb.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        cb.Margin = new Avalonia.Thickness(0,5,45,0);
        cb.Padding = new Avalonia.Thickness(0);

        return cb;
    }
    private Button Delete()
    {
        Button btn = new Button();
        btn.Tag = _task;
        btn.Click += _window!.DeleteTask;
        btn.Content = "🗑";
        btn.Background = Brushes.Transparent;
        btn.FontSize = 20;
        btn.Width = 25;
        btn.Height = 25;
        btn.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right;
        btn.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        btn.Margin = new Avalonia.Thickness(0,6,15,0);
        btn.Padding = new Avalonia.Thickness(0);
        return btn;
    }
}
