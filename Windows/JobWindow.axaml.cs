using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using TodoList.Classes;

namespace TodoList.Windows;

public partial class JobWindow : Window
{
    private Job _job = new Job();
    public JobWindow()
    {
        InitializeComponent();
    }
    
    public JobWindow(Job job, string mode)
    {
        InitializeComponent();
        _job = job;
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
    }

    private void btnAddTask_Clicked(object? sender, RoutedEventArgs e)
    {
        if (tbTask.Text != null && tbTask.Text.Length > 0)
        {
            lbTasks.Items.Add(tbTask.Text);
        }
    }
    private void btnSaveTask_Clicked(object? sender, RoutedEventArgs e)
    { 
        btnAddTask.Click -= btnSaveTask_Clicked;
        btnAddTask.Click += btnAddTask_Clicked;
        btnAddTask.Content = "Add";
        //remove old item from list
        //insert update item into list at same index

    }

    private void btnEditTask_Clicked(object sender, RoutedEventArgs e)
    {
        if (lbTasks.SelectedItem != null)
        {
            tbTask.Text = lbTasks.SelectedItem.ToString();
            btnAddTask.Click -= btnAddTask_Clicked;
            btnAddTask.Content = "Save";
            btnAddTask.Click += btnSaveTask_Clicked;
        }
    }


    private void btnDeleteTask_Clicked(object sender, RoutedEventArgs e)
    {
        if (lbTasks.SelectedItem != null)
        {
            lbTasks.Items.Remove(lbTasks.SelectedItem);
        }
    }
    private void btnCreateJob_Clicked(object? sender, RoutedEventArgs e)
    {
        if (tbTitle.Text != null && tbTitle.Text.Length > 0)
        {
            _job.Title = tbTitle.Text;
            CompileTasks();
        }
    }
    private void CompileTasks()
    {
        List<string> tasks = new List<string>();
        
        foreach (ListBoxItem? item in lbTasks.Items)
        {
            tasks.Add(item?.ToString() ?? string.Empty);
        }
        _job.Tasks = tasks;
    }
    private void CreateJob()
    {
        //add job to db
        //close window
    }
    private void btnSaveJob_Clicked(object? sender, RoutedEventArgs e)
    {
        //Replacement button click function for when using the window to edit a job   
    }

    private void btnCancel_Clicked(object sender, RoutedEventArgs e)
    {
        this.Close();
    }
}