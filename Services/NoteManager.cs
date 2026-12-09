using Exceptions;
using Models.Interfaces;
using Spectre.Console;

namespace Services;

public class NoteManager
{
    private List<INote> _notesList = new List<INote>();

    public List<INote> NotesList
    {
        get => _notesList;
    }

    public void AddNote(INote note)
    {
        var titleExists = _notesList.Any(theNote => theNote.Title == note.Title);
        if(titleExists)
        {
            throw new TitleExistsException();
        }
        
        _notesList.Add(note);
    }

    public void Delete(INote note)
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

    public INote GetNote(int index)
    {
        //TODO: implement method
        return null;
    }


}