namespace Models;

class TodosNote : Note
{
    private List<Todo> _todoList = new List<Todo>();

    public List<Todo> TodoList { get => _todoList; set => _todoList = value; }

    public void AddTodo(Todo theTodo)
    {
        _todoList.Add(theTodo);
    }

}