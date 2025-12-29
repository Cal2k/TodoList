using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
namespace TodoList.Classes;

public class Sql
{
    private SqliteConnection _con = new SqliteConnection();
    private SqliteCommand _cmd = new SqliteCommand();
    private SqliteDataReader? _dr;

    private string _filePath = string.Empty;
    private string _dbPath = string.Empty;

//DATABASE STARTUP CONFIG
    public void Configure()
    {
        CreateDbPath();
        CreateDbConnection();
        CheckDatabase();
    }
    private void CreateDbPath()
    {
        var folder = Environment.SpecialFolder.MyDocuments;
        string folderPath = Path.Join(Environment.GetFolderPath(folder), "todo");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
        _filePath = Path.Join(folderPath, "todo.db");
        _dbPath = "Data Source=" + _filePath + ";";
    }
    private void CreateDbConnection()
    {
        _con = new SqliteConnection(_dbPath);
    }
    private void CheckDatabase()
    {
        if (!File.Exists(_filePath))
        {
            string createJobTabel = "CREATE TABLE jobs (id INTEGER PRIMARY KEY AUTOINCREMENT, title TEXT)";
            string createTaskTabel = "CREATE TABLE tasks (id INTEGER PRIMARY KEY AUTOINCREMENT, jobid INTEGER, task TEXT, priority INTEGER, complete INTEGER)";
            try
            {
                _con.Open();
                _cmd = new SqliteCommand(createJobTabel, _con);
                _cmd.ExecuteNonQuery();
                _cmd = new SqliteCommand(createTaskTabel, _con);
                _cmd.ExecuteNonQuery();
                _con.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }


//ADD RECORD TO DB
    public void AddJob(Job job)
    {
        string InsertJob = "INSERT INTO jobs (title) VALUES (@title)";
        try
        {
            _con.Open();
            _cmd = new SqliteCommand(InsertJob, _con);
            _cmd.Parameters.AddWithValue("@title", job.Title);
            _cmd.ExecuteNonQuery();
            job.id = GetJobID(job.Title);

            foreach (Task task in job.Tasks)
            {
                string query = "INSERT INTO tasks (jobid, task, priority, complete) VALUES (@jobid, @task, @priority, @complete)";
                _con.Open();
                _cmd = new SqliteCommand(query, _con);
                _cmd.Parameters.AddWithValue("@jobid", job.id);
                _cmd.Parameters.AddWithValue("@task", task.task);
                _cmd.Parameters.AddWithValue("@priority", task.priority);
                _cmd.Parameters.AddWithValue("@complete", task.complete);
                _cmd.ExecuteNonQuery();
                _con.Close();
            }

            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }
    public int GetJobID(string title)
    {
        string query = "SELECT id FROM jobs WHERE title = @title";
        _cmd = new SqliteCommand(query, _con);
        _cmd.Parameters.AddWithValue("@title", title);
        int id = 0;
        try
        {
            _con.Open();
            _dr = _cmd.ExecuteReader();
            while (_dr.Read())
            {
                id = _dr.GetInt32(0);
            }
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }

        return id;
    }
    public int CountJobs()
    {
        string CountQuery = "SELECT COUNT(*) FROM jobs";
        int count = 0;
        try
        {
            _con.Open();
            _cmd = new SqliteCommand(CountQuery, _con);
            count = Convert.ToInt32(_cmd.ExecuteScalar());
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
            return count;
    }
    private int CountTasks()
    {
        string CountQuery = "SELECT COUNT(*) FROM tasks";
        int count = 0;
        try
        {
            _con.Open();
            _cmd = new SqliteCommand(CountQuery, _con);
            count = Convert.ToInt32(_cmd.ExecuteScalar());
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
            return count;
    }
    public List<Job> GetJobs()
    {
        List<Job> jobs = new List<Job>();
        string query = "SELECT id, title FROM jobs";
        try
        {
            _con.Open();
            _cmd = new SqliteCommand(query, _con);
            _dr = _cmd.ExecuteReader();
            while (_dr.Read())
            {
                Job job = new Job
                {
                    id = _dr.GetInt32(0),
                    Title = _dr.GetString(1),
                    Tasks = new List<Task>()
                };
                jobs.Add(job);
            }

            foreach (Job job in jobs)
            {
                job.Tasks = GetJobTasks(job.id);
            }
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        return jobs;
    }

    private List<Task> GetJobTasks(int id)
    {
        List<Task> tasks = new List<Task>();
        string queryUnComplete = "SELECT * FROM tasks WHERE jobid = @id AND complete = 0";
        _cmd = new SqliteCommand(queryUnComplete, _con);
        _cmd.Parameters.AddWithValue("@id", id);
        try
        {
            _dr = _cmd.ExecuteReader();
            while (_dr.Read())
            {
                Task task = new Task();
                task.id = _dr.GetInt32(0);
                task.jobid = _dr.GetInt32(1);
                task.task = _dr.GetString(2);
                task.priority = _dr.GetInt32(3);
                task.complete = _dr.GetInt32(4);
                tasks.Add(task);
            }

            string queryComplete = "SELECT * FROM tasks WHERE jobid = @id AND complete = 1";
            _cmd = new SqliteCommand(queryComplete, _con);
            _cmd.Parameters.AddWithValue("@id", id);
            _dr = _cmd.ExecuteReader();
            while (_dr.Read())
            {
                Task task = new Task();
                task.id = _dr.GetInt32(0);
                task.jobid = _dr.GetInt32(1);
                task.task = _dr.GetString(2);
                task.priority = _dr.GetInt32(3);
                task.complete = _dr.GetInt32(4);
                tasks.Add(task);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        return tasks;
    }

    public Job GetJob(int id)
    {
        Job job = new Job();
        string query = "SELECT * FROM jobs WHERE id = " + id;
        try
        {
            _con.Open();
            _cmd = new SqliteCommand(query, _con);
            _dr = _cmd.ExecuteReader();
            while (_dr.Read())
            {
                    job.id = _dr.GetInt32(0);
                    job.Title = _dr.GetString(1);
            }
            job.Tasks = GetJobTasks(job.id);
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        return job;

    }

    public void DeleteJob(int id)
    {
        string query = "DELETE FROM jobs WHERE id = " + id;
        try
        {
            _con.Open();
            _cmd = new SqliteCommand(query, _con);
            _cmd.ExecuteNonQuery();
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }
    
    public void DeleteTask(Task task)
    {
        string query = "DELETE FROM tasks WHERE id = @id";
        _cmd = new SqliteCommand(query, _con);
        _cmd.Parameters.AddWithValue("@id", task.id);
        try
        {
            _con.Open();
            _cmd.ExecuteNonQuery();
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }

    public void UpdateJob(Job job)
    {
        string query = "UPDATE jobs SET title = @Title WHERE id = @Id";
        try
        {
            _con.Open();
            _cmd = new SqliteCommand(query, _con);
            _cmd.Parameters.AddWithValue("@Title", job.Title);
            _cmd.Parameters.AddWithValue("@Id", job.id);
            _cmd.ExecuteNonQuery();
            
            string deleteQuery = "DELETE FROM tasks where jobid = @JobID";
            _cmd = new SqliteCommand(deleteQuery, _con);
            _cmd.Parameters.AddWithValue("@JobID", job.id);
            _cmd.ExecuteNonQuery();

            foreach (Task task in job.Tasks)
            {
                string insertQuery = "INSERT INTO tasks (jobid, task, priority, complete) VALUES (@JobID, @Task, @Priority, @Complete)";
                _cmd = new SqliteCommand(insertQuery, _con);
                _cmd.Parameters.AddWithValue("@JobID", job.id);
                _cmd.Parameters.AddWithValue("@Task", task.task);
                _cmd.Parameters.AddWithValue("@Priority", task.priority);
                _cmd.Parameters.AddWithValue("@Complete", task.complete);
                _cmd.ExecuteNonQuery();
            }
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }

    public void UpdateTaskState(Task task)
    {
        string query = "UPDATE tasks SET complete = @complete WHERE id = @Id";
        try
        {
            _con.Open();
            _cmd = new SqliteCommand(query, _con);
            _cmd.Parameters.AddWithValue("@complete", task.complete);
            _cmd.Parameters.AddWithValue("@Id", task.id);
            _cmd.ExecuteNonQuery();
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }
}
