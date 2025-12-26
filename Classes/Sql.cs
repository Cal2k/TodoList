using System;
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
            string createTable = "CREATE TABLE jobs (id INTEGER PRIMARY KEY, title TEXT, tasks TEXT)";
            try
            {
                _con.Open();
                _cmd = new SqliteCommand(createTable, _con);
                _cmd.ExecuteNonQuery();
                _con.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }


    public void AddJob(Job job)
    {
        string InsertJob = "INSERT INTO jobs (id, title, tasks) VALUES (@id, @title, @tasks)";
        _cmd = new SqliteCommand(InsertJob, _con);
        _cmd.Parameters.AddWithValue("@id", job.id);
        _cmd.Parameters.AddWithValue("@title", job.Title);
        _cmd.Parameters.AddWithValue("@tasks", job.Tasks);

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
}
