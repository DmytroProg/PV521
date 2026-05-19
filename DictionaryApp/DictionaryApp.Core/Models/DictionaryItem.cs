namespace DictionaryApp.Core.Models;

public class DictionaryItem
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string SourceLanguage { get; set; }
    public string DestinationLanguage { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }
}