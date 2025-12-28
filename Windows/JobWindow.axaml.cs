using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using TodoList.Classes;

namespace TodoList.Windows;

public partial class JobWindow : Window
{
    private Job _job = new Job();
    private Sql _sql = new Sql();
    private int _currentTaskId;
    public JobWindow()
    {
        InitializeComponent();
    }
    
    public JobWindow(Job job, Sql sql, string mode)
    {
        InitializeComponent();
        _job = job;
        _sql = sql;
        if (mode != "New")
        {
            EditMode();
        }
    }

    private void EditMode()
    {
        btnCreateJob.Content = "Save";
        btnCreateJob.Click -= btnCreateJob_Clicked;
        btnCreateJob.Click += btnSaveJob_Clicked;
        tbTitle.Text = _job.Title;
        string[] splitTasks = _job.Tasks.Split("*S*");
        foreach (string s in splitTasks)
        {
            if (!string.IsNullOrWhiteSpace(s))
            {
                lbTasks.Items.Add(s);
            }
        }
    }

//TASK BUTTON CLICKS
    private void btnAddTask_Clicked(object? sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(tbTask.Text))
        {
            lbTasks.Items.Add(tbTask.Text);
            tbTask.Text = string.Empty;
        }
    }
    private void btnSaveTask_Clicked(object? sender, RoutedEventArgs e)
    { 
        btnAddTask.Click -= btnSaveTask_Clicked;
        btnAddTask.Click += btnAddTask_Clicked;
        btnAddTask.Content = "Add";
        lbTasks.Items.RemoveAt(_currentTaskId);
        lbTasks.Items.Insert(_currentTaskId, tbTask.Text);
        tbTask.Text = string.Empty;
    }
    private void btnEditTask_Clicked(object sender, RoutedEventArgs e)
    {
        if (lbTasks.SelectedItem != null)
        {
            _currentTaskId = lbTasks.SelectedIndex;
            tbTask.Text = lbTasks.SelectedItem.ToString();
            btnAddTask.Click -= btnAddTask_Clicked;
            btnAddTask.Content = "Save";
            btnAddTask.Click += btnSaveTask_Clicked;
        }
    }
    private void BtnUp_Clicked(object sender, RoutedEventArgs e)
    {
        int index = lbTasks.SelectedIndex;

        if (index > 0)
        {
            var item = lbTasks.Items[index];
            lbTasks.Items.RemoveAt(index);
            lbTasks.Items.Insert(index - 1, item);
            lbTasks.SelectedIndex = index - 1;
        }
    }
    private void BtnDown_Clicked(object sender, RoutedEventArgs e)
    {
        int index = lbTasks.SelectedIndex;

        if (index >= 0 && index < lbTasks.Items.Count -1)
        {
            var item = lbTasks.Items[index];
            lbTasks.Items.RemoveAt(index);
            lbTasks.Items.Insert(index + 1, item);
            lbTasks.SelectedIndex = index + 1;
        }        
    }
    private void btnDeleteTask_Clicked(object sender, RoutedEventArgs e)
    {
        if (lbTasks.SelectedItem != null)
        {
            lbTasks.Items.Remove(lbTasks.SelectedItem);
        }
    }
    
//JOB BUTTON CLICKS
    private void btnCreateJob_Clicked(object? sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(tbTitle.Text))
        {
            _job.Title = tbTitle.Text;
            CompileTasks();
            _job.id = _sql.CountJobs() + 1;
            try
            {
                _sql.AddJob(_job);
                this.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
    private void btnSaveJob_Clicked(object? sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(tbTitle.Text) && tbTitle.Text != _job.Title)
        {
            _job.Title = tbTitle.Text;
        }
        CompileTasks();
        _sql.UpdateJob(_job);
        this.Close();
    }    
    
    
    private void CompileTasks()
    {
        List<string> tasks = new List<string>();
        
        foreach (var item in lbTasks.Items)
        {
            tasks.Add(item?.ToString() ?? string.Empty);
        }
        string tasksString = string.Empty;
        foreach (string s in tasks)
        {
            if (!string.IsNullOrWhiteSpace(s))
            {
                tasksString = tasksString + s + "*S*";
            }
        }
        _job.Tasks = tasksString;
    }

    private void btnCancel_Clicked(object sender, RoutedEventArgs e)
    {
        this.Close();
    }
}