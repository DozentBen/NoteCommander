using Models;
using Services;

var manager = new NoteManager();

bool weitereNotiz = true;

while (weitereNotiz)
{
    var consoleInput = "";
    var inputNote = new Note();

    Console.Write("Gib einen Titel ein: ");
    inputNote.Title = Console.ReadLine() ?? "";

    Console.Write("Gib deine Notiz ein: ");
    inputNote.Content = Console.ReadLine() ?? "";

    Console.Write("Todos zu dieser Notiz anlegen? (j/n): ");
    consoleInput = Console.ReadLine() ?? "";

    if (consoleInput == "j")
    {
        var todosNote = new TodosNote();
        todosNote.Content = inputNote.Content;
        todosNote.Title = inputNote.Title;
        inputNote = todosNote;
        
        bool moreTodos = true;
        while (moreTodos)
        {
            Console.Write("Gib einen Titel für das Todo ein: ");
            var todoTitle = Console.ReadLine() ?? "";
            var todo = new Todo(todoTitle);
            todosNote.AddTodo(todo);
            
            Console.Write("Weiteres Todo erstellen? (j/n): ");
            consoleInput = Console.ReadLine() ?? "";

            if (consoleInput == "n")
            {
                moreTodos = false;
            }
        }
    }

    // Notiz in den Notiz-Speicher legen:
    manager.AddNote(inputNote);

    Console.WriteLine();
    manager.Display();
    Console.WriteLine();

    Console.Write("Weitere Notiz erstellen? (j/n): ");
    consoleInput = Console.ReadLine() ?? "";

    if (consoleInput == "n")
    {
        weitereNotiz = false;
    }
}


