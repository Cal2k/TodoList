using System;
using System.Collections.Generic;
using System.Linq;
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
        StartUp();
    }

    private void StartUp()
    {
        _sql.Configure();
        WindowSetup();
        GenerateMainWindowUi windowUi = new GenerateMainWindowUi();
        windowUi.Create(this);
        PopulateJobsListBox();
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
    private void PopulateJobsListBox()
    {
        Console.WriteLine("Populating Jobs");
        ListBox? jobsListBox = grid.Children.OfType<ListBox>().FirstOrDefault(lb => lb.Name == "lbJobs");
        jobsListBox?.Items.Clear();
        
        GenerateJobListBoxItem jlbi = new GenerateJobListBoxItem();
        List<Job> jobs = _sql.GetJobs();
        foreach (Job job in jobs)
        {
            jobsListBox?.Items.Add(jlbi.Create(job, jobsListBox));
        }
    }
    public void ListBoxSelectionChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ListBox lb && lb.SelectedItem is ListBoxItem lbi)
        {
            Console.WriteLine(lbi.Tag?.ToString());
        }
    }
    public void btnTest_Clicked(object? sender, RoutedEventArgs e)
    {
        JobWindow jobWindow = new JobWindow(_job, _sql, "New");
        jobWindow.Show();
    }

    public async void btnEditJob_Clicked(object? sender, RoutedEventArgs e)
    {
        var listBox = grid.Children.OfType<ListBox>().FirstOrDefault(lb => lb.Name == "lbJobs");
        if (listBox?.SelectedItem is ListBoxItem lbi && lbi.Tag != null)
        {
            _job = _sql.GetJob(Convert.ToInt32(lbi.Tag));
            JobWindow jobWindow = new JobWindow(_job, _sql, "Edit");
            await jobWindow.ShowDialog(this);
            PopulateJobsListBox();
        }
    }

    public void btnDeleteJob_Clicked(object? sender, RoutedEventArgs e)
    {
        var listBox = grid.Children.OfType<ListBox>().FirstOrDefault(lb => lb.Name == "lbJobs");
        if (listBox?.SelectedItem is ListBoxItem lbi && lbi.Tag != null)
        {
            _sql.DeleteJob(Convert.ToInt32(lbi.Tag));
            PopulateJobsListBox();
        }
    }
}