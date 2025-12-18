namespace ChatRoom.Models;

/// <summary>
/// Представлява потребител в чат стаята
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Email { get; set; }
    public DateTime JoinedAt { get; set; }
    public List<Message> Messages { get; set; }

    public User(int id, string name, string? email = null)
    {
        Id = id;
        Name = name;
        Email = email;
        JoinedAt = DateTime.Now;
        Messages = new List<Message>();
    }

    /// <summary>
    /// Връща броя съобщения на потребителя
    /// </summary>
    public int MessageCount => Messages.Count;

    public override string ToString() => $"User: {Name} (ID: {Id}, Messages: {MessageCount})";
}

