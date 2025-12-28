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
            string createJobTabel = "CREATE TABLE jobs (id INTEGER PRIMARY KEY, title TEXT)";
            string createTaskTabel = "CREATE TABLE tasks (id INTEGER PRIMARY KEY, jobid INTEGER, task TEXT)";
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
        string InsertJob = "INSERT INTO jobs (id, title) VALUES (@id, @title)";
        _cmd = new SqliteCommand(InsertJob, _con);
        _cmd.Parameters.AddWithValue("@id", job.id);
        _cmd.Parameters.AddWithValue("@title", job.Title);
        try
        {
            _con.Open();
            _cmd.ExecuteNonQuery();
            job.id = GetJobID(job.Title);
            int taskCount = CountTasks() + 1;

            foreach (string s in job.Tasks)
            {
                string query = "INSERT INTO tasks (id, jobid, task) VALUES (@id, @jobid, @task)";
                _con.Open();
                _cmd = new SqliteCommand(query, _con);
                _cmd.Parameters.AddWithValue("@id", taskCount);
                _cmd.Parameters.AddWithValue("@jobid", job.id);
                _cmd.Parameters.AddWithValue("@task", s);
                _cmd.ExecuteNonQuery();
                _con.Close();
                taskCount++;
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
                    Tasks = new List<string>()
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

    private List<string> GetJobTasks(int id)
    {
        List<string> tasks = new List<string>();
        string query = "SELECT * FROM tasks WHERE jobid = " + id;
        try
        {
            _cmd = new SqliteCommand(query, _con);
            _dr = _cmd.ExecuteReader();
            while (_dr.Read())
            {
                tasks.Add(_dr.GetString(2));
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

            foreach (string s in job.Tasks)
            {
                string insertQuery = "INSERT INTO tasks (jobid, task) VALUES (@JobID, @Task)";
                _cmd = new SqliteCommand(insertQuery, _con);
                _cmd.Parameters.AddWithValue("@JobID", job.id);
                _cmd.Parameters.AddWithValue("@Task", s);
                _cmd.ExecuteNonQuery();
            }
            _con.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }
}
