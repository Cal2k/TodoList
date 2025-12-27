using System;
using System.Collections.Generic;
using Avalonia.Controls;

namespace TodoList.Classes;

public class GenerateJobListBoxItem
{
    private Job _job = new Job();
    private ListBox _lb = new ListBox();
    public ListBoxItem Create(Job job, ListBox jobsListBox)
    {
        _job = job;
        _lb = jobsListBox;
        ListBoxItem lbi = new ListBoxItem();

        Grid g = grid();
        g.Children.Add(label());
        g.Children.Add(listBox(g));
        lbi.Content = g;
        lbi.Height = g.Height + 20;
            Console.WriteLine("ListboxItem Height: " + lbi.Height.ToString());
            Console.WriteLine("Grid Height: " + g.Height.ToString());
        return lbi;        
    }

    private Grid grid()
    {
        Grid g = new Grid();
        g.Width = _lb.Width;
        g.Height = 20;
        return g;
    }
    private Label label()
    {
        Label l = new Label();
        l.Content = _job.Title;
        l.FontSize = 14;
        return l;
    }
    private ListBox listBox(Grid g)
    {
        ListBox lb = new ListBox();
        lb.Width = _lb.Width;
        lb.Height = 20;
        lb.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
        lb.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        lb.Margin = new Avalonia.Thickness(0,30,0,0);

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

                lb.Items.Add(lbi);
                lb.Height = lb.Height + 20;
                g.Height = g.Height + 20;
            }
        }

        return lb;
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
