using Models;
using Spectre.Console;

namespace Services;

class NoteManager
{
    private List<Note> _notesList = new List<Note>();

    public void AddNote(Note note)
    {
        _notesList.Add(note);
    }

    public void Delete(Note note)
    {
        //TODO: implement method
    }

    public void Display()
    {
        var table = new Table();

        table.AddColumn("Title");
        table.AddColumn("Content");
        table.AddColumn("Date");

        // Notizen als Tabellenzeilen einfügen
        foreach (var note in _notesList)
        {
            table.AddRow(
                note.Title,
                note.Content,
                note.Date.ToString()
            );
        }
        // Tabelle ausgeben
        AnsiConsole.Write(table);
    }

    public Note GetNote(int index)
    {
        //TODO: implement method
        return null;
    }


}