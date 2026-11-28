namespace Models;

class Todo
{
    public bool IsDone {get; set;}
    public string Title {get; set;}
    
    public Todo(string title) 
    {
        IsDone = false;
        Title = title;
    }
}