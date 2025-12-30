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
    private ListBox? _jobsListBox = new ListBox();

    public MainWindow()
    {
        InitializeComponent();
        StartUp();
    }

    private void StartUp()
    {
        _sql.Configure();
        ConfigureWindowPosition();
        MainWindowUi windowUi = new MainWindowUi();
        windowUi.Create(this);
        _jobsListBox = grid.Children.OfType<ListBox>().FirstOrDefault(lb => lb.Name == "lbJobs");
        PopulateJobsListBox();
    }
    private void ConfigureWindowPosition()
    {
        WindowSize windowSize = new WindowSize();
        var Screen = Screens;
        WindowPosition windowPosition = windowSize.Calculate(Screen);
        Position = new Avalonia.PixelPoint(windowPosition.PosX, windowPosition.PosY);
        this.Width = windowPosition.Width;
        this.Height = windowPosition.Height;
    }
    
    private void PopulateJobsListBox()
    {
        _jobsListBox?.Items.Clear();
        
        JobListBoxItem jlbi = new JobListBoxItem();
        List<Job> jobs = _sql.GetJobs();
        foreach (Job job in jobs)
        {
            _jobsListBox?.Items.Add(jlbi.Create(job, this, _jobsListBox));
        }
    }
    
    public async void btnCreateNewJob_Clicked(object? sender, RoutedEventArgs e)
    {
        JobWindow jobWindow = new JobWindow(_job, _sql, "New");
        await jobWindow.ShowDialog(this);
        PopulateJobsListBox();
    }
    public async void btnEditJob_Clicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            if (btn.Tag is Job j)
            {
                JobWindow jobWindow = new JobWindow(j, _sql, "Edit");
                await jobWindow.ShowDialog(this);
                PopulateJobsListBox();
            }
        }
    }

    public void MoveJobUp(object? sender, RoutedEventArgs e)
    {
        if (_jobsListBox!.SelectedItem != null)
        {
            int index = _jobsListBox.SelectedIndex;

            if (index > 0)
            {
                var item = _jobsListBox.Items[index];
                _jobsListBox.Items.RemoveAt(index);
                _jobsListBox.Items.Insert(index - 1, item);
                _jobsListBox.SelectedIndex = index - 1;
            }
        }
    }

    public void MoveJobDown(object? sender, RoutedEventArgs e)
    {
        if (_jobsListBox!.SelectedItem != null)
        {
            int index = _jobsListBox.SelectedIndex;

            if (index >= 0 && index < _jobsListBox.Items.Count -1)
            {
                var item = _jobsListBox.Items[index];
                _jobsListBox.Items.RemoveAt(index);
                _jobsListBox.Items.Insert(index + 1, item);
                _jobsListBox.SelectedIndex = index + 1;
            }  
        }
    }

    public void Delete(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            if (btn.Tag is Job job)
            {
                _sql.DeleteJob(Convert.ToInt32(job.id));

                foreach (Task task in job.Tasks)
                {
                    _sql.DeleteTask(task);
                }

                PopulateJobsListBox();
            }

            if (btn.Tag is Task tsk)
            {
                _sql.DeleteTask(tsk);
                PopulateJobsListBox();
            }
        }
    }

    public void CheckBoxChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is CheckBox cb && cb.Tag is Task task) 
        {
            if (cb.IsChecked == true)
            {
                task.complete = 1;
                _sql.UpdateTaskState(task);
            }
            else
            {
                task.complete = 0;
                _sql.UpdateTaskState(task);
            }
            PopulateJobsListBox();
        }
    }

    public void QuitApplication(object? sender, RoutedEventArgs e)
    {
        if (sender is MenuItem)
        {
            this.Close();
        }
    }
}