using System;

namespace TodoList.Classes;

public class Task
{
    public int id {get; set;} = 0;
    public int jobid {get;set;} =0;
    public string task {get;set;} = string.Empty;
    public int priority {get;set;} = 0;
    public int complete {get;set;} = 0;
}
