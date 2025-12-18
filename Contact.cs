namespace ChatRoom.Models;

/// <summary>
/// Представлява контакт на потребител
/// </summary>
public class Contact
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public ContactType Type { get; set; }
    public bool IsOnline { get; set; }

    public Contact(int id, string name, ContactType type = ContactType.Friend)
    {
        Id = id;
        Name = name;
        Type = type;
        IsOnline = false;
    }

    public override string ToString() => $"{Name} ({Type}) - {(IsOnline ? "Online" : "Offline")}";
}

/// <summary>
/// Тип на контакта - за switch pattern matching с when клауза
/// </summary>
public enum ContactType
{
    Friend,
    Family,
    Work,
    Blocked,
    Unknown
}

