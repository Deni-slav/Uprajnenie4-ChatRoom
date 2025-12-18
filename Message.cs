namespace ChatRoom.Models;

/// <summary>
/// Представлява съобщение в чат стаята
/// </summary>
public class Message
{
    public int Id { get; set; }
    public string Text { get; set; }
    public DateTime SentAt { get; set; }
    public User Author { get; set; }
    public MessageType Type { get; set; }

    public Message(int id, string text, User author, MessageType type = MessageType.Text)
    {
        Id = id;
        Text = text;
        Author = author;
        SentAt = DateTime.Now;
        Type = type;
    }

    /// <summary>
    /// Дължина на съобщението
    /// </summary>
    public int Length => Text.Length;

    public override string ToString() => $"[{SentAt:HH:mm}] {Author.Name}: {Text}";
}

/// <summary>
/// Тип на съобщението - за switch pattern matching
/// </summary>
public enum MessageType
{
    Text,
    Image,
    File,
    System,
    Emoji
}

