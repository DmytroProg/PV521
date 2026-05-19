namespace DictionaryApp.Core.Models;

public class User
{
    public int Id { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }

    public string Email { get; set; }
    
    public string FullName => $"{FirstName} {LastName}";
    
    public DateTime BirthDate { get; set; }

    public DateTime CreatedAt { get; set; }
}