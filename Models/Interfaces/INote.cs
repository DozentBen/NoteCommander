using System.Text.Json.Serialization;

namespace Models.Interfaces;

[JsonDerivedType(typeof(Note), typeDiscriminator: "note")]
[JsonDerivedType(typeof(TodosNote), typeDiscriminator: "todo")]
public interface INote
{
    public string Title {get; set;}

    public string Content {get; set;}

    public DateTime Date { get; set; }

    public INote Copy(string newTitle);

    public string ToString();

}