using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Media;

namespace TodoList.Classes;

public class GenerateJobListBoxItem
{
    private Job _job = new Job();
    private MainWindow? _window;
    private ListBox _listBoxJobs = new ListBox();
    private Grid _container = new Grid();
    private Grid _titleContainer = new Grid();
    private ListBox _tasks = new ListBox();


    public ListBoxItem Create(Job job, MainWindow window, ListBox listboxJobs)
    {
        _job = job;
        _window = window;
        _listBoxJobs = listboxJobs;
        ListBoxItem lbi = new ListBoxItem();
        lbi.Tag = _job.id;

        _container = ListboxItemContainer();
        _titleContainer = TitleContainer();
        _container.Children.Add(_titleContainer);
        _tasks = listBox();
        _container.Children.Add(_tasks);
        _container.Height = _titleContainer.Height + _tasks.Height;

        lbi.Content = _container;
        lbi.Height = _container.Height;
        return lbi;        
    }

    private Grid ListboxItemContainer()
    {
        //Grid used to contain the listbox item.
        //Grid height is adjusted to allow for expanding and collasping the listboxitem
        Grid g = new Grid();
        g.Width = _listBoxJobs.Width;
        g.Height = 20;
        return g;
    }

    private Grid TitleContainer()
    {
        //Grid used to contain the title and edit & complete buttons
        //Grid height is used for the collasped height, height left unset to allow for text wrapping flexability
        
        Grid g = new Grid();
        g.Width = _container!.Width;
        g.Name = "gridTitleContainer";
        g.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
        g.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        g.Margin = new Avalonia.Thickness(0);
        g.ColumnDefinitions = new ColumnDefinitions("*,50,80");
        g.Height = 35;
        var title = Title();
        Grid.SetColumn(title,0);
        g.Children.Add(title);

        var edit = EditButton();
        Grid.SetColumn(edit,1);
        g.Children.Add(edit);
        
        var delete = DeleteButton();
        Grid.SetColumn(delete,2);
        g.Children.Add(delete);
        return g;
    }
    private TextBlock Title()
    {
        TextBlock tb = new TextBlock();
        tb.Text = _job.Title;
        tb.FontSize = 14;
        tb.Width = _titleContainer.Width - 130;
        tb.TextAlignment = TextAlignment.Left;
        tb.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        tb.Margin = new Avalonia.Thickness(2,0,0,0);
        tb.Padding = new Avalonia.Thickness(0);
        tb.TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        return tb;
    }
    private Button EditButton()
    {
        Button btn = new Button();
        btn.Content = "Edit";
        btn.Width = 40;
        btn.Height = 20;
        btn.Click += _window!.btnEditJob_Clicked;
        btn.Tag = _job;
        btn.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        btn.HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        btn.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        btn.VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center;
        btn.Padding = new Avalonia.Thickness(0);
        btn.Margin = new Avalonia.Thickness(0);
        return btn;
    }
    private Button DeleteButton()
    {
        Button btn = new Button();
        btn.Content = "Complete";
        btn.Width = 70;
        btn.Height = 20;
        btn.Click += _window!.btnDeleteJob_Clicked;
        btn.Tag = _job;
        btn.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        btn.HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        btn.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        btn.VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center;
        btn.Padding = new Avalonia.Thickness(0);
        btn.Margin = new Avalonia.Thickness(0);
        return btn;
    }

    private ListBox listBox()
    {
        ListBox tasksListBox = new ListBox();
        tasksListBox.Width = _listBoxJobs.Width;
        tasksListBox.Name = "listboxJobTasks";
        tasksListBox.Height = 20;
        tasksListBox.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
        tasksListBox.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        tasksListBox.Margin = new Avalonia.Thickness(0,_titleContainer.Height,0,0);

        List<string> tasks = SplitTasks();

        foreach (string task in tasks)
        {
            if (!string.IsNullOrEmpty(task))
            {
                ListBoxItem lbi = new ListBoxItem();
                lbi.Height = 20;

                Label text = new Label();
                text.Content = task;
                text.Height = 20;
                text.VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Top;
                text.HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Left;
                text.Padding = new Avalonia.Thickness(0);
                
                lbi.Content = text;
                tasksListBox.Items.Add(lbi);
                tasksListBox.Height = tasksListBox.Height + 20;
            }
        }

        return tasksListBox;
    }
    private List<string> SplitTasks()
    {
        List<string> tasks = new List<string>();
        string[] splitTasks = _job.Tasks.Split("*S*");
        foreach (string s in splitTasks)
        {
            tasks.Add(s);
        }
        return tasks;
    }
}
