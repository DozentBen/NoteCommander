namespace Models;

class TodosNote : Note
{
    private List<Todo> _todoList = new List<Todo>();

    public override string Content
    {
        get
        {
            var output = base.Content;
            if(_todoList.Count > 0)
            {
                output += "\nTodos:";
            }
            foreach (var todo in _todoList)
            {
                output += $"\n   {(todo.IsDone ? "[[\u2713]]": "[[ ]]")} {todo.Title}";
            }
            return output;
        } set => base.Content = value;
    }

    public void AddTodo(Todo theTodo)
    {
        _todoList.Add(theTodo);
    }

}