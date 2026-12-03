namespace Models.Interfaces;
public interface INote
{
    public string Title {get; set;}

    public string Content {get; set;}

    public DateTime Date {get; }

    public INote Copy(string newTitle);

    public string ToString();

}