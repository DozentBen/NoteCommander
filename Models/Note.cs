using Models.Interfaces;

namespace Models;
public class Note : INote
{
    // properties
    public virtual string Content {get; set;}

    private string _title;
    public string Title 
    { 
        get => _title; 
        set {
            if (value.Length >= 5)
            {
                _title = value;
            } else
            {
                Console.WriteLine("Der Titel muss mehr als 5 Zeichen lang sein.");
            }
        }
    }

    private DateTime _date;
    public DateTime Date { get => _date; set => _date = value; }

    public Note()
    {
        _date = DateTime.Now;
    }


    // methods
    public override string ToString()
    {
         return $"Titel: {Title}\nInhalt: {Content}\nDatum: {_date}";
    }

    public INote Copy(string newTitle)
    {
        return null;
    }

}