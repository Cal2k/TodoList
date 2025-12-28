using System;
using System.Collections.Generic;

namespace TodoList.Classes;

public class Job
{
    public int id {get;set;}
    public string Title {get;set;} = string.Empty;
    public List<string> Tasks {get;set;} = new List<string>();
}
