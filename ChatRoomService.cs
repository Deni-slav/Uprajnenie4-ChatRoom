using ChatRoom.Models;

namespace ChatRoom.Services;

/// <summary>
/// Сервиз за управление на чат стаята
/// </summary>
public class ChatRoomService
{
    private List<User> _users;
    private List<Message> _messages;
    private List<Contact> _contacts;
    private int _nextMessageId;
    private int _nextUserId;
    private int _nextContactId;

    public ChatRoomService()
    {
        _users = new List<User>();
        _messages = new List<Message>();
        _contacts = new List<Contact>();
        _nextMessageId = 1;
        _nextUserId = 1;
        _nextContactId = 1;
    }

    #region User Management

    /// <summary>
    /// Добавя нов потребител
    /// </summary>
    public User AddUser(string name, string? email = null)
    {
        var user = new User(_nextUserId++, name, email);
        _users.Add(user);
        return user;
    }

    /// <summary>
    /// Връща всички потребители
    /// </summary>
    public IReadOnlyList<User> GetUsers() => _users.AsReadOnly();

    /// <summary>
    /// Намира потребител по име
    /// </summary>
    public User? FindUserByName(string name) => 
        _users.FirstOrDefault(u => u.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    #endregion

    #region Message Management

    /// <summary>
    /// Добавя ново съобщение - използва switch pattern matching
    /// </summary>
    public Message AddMessage(User author, string text, MessageType type = MessageType.Text)
    {
        var message = new Message(_nextMessageId++, text, author, type);
        _messages.Add(message);
        author.Messages.Add(message);

        // Switch pattern matching за различни типове съобщения
        var notification = type switch
        {
            MessageType.Text => $"Ново текстово съобщение от {author.Name}",
            MessageType.Image => $"Ново изображение от {author.Name}",
            MessageType.File => $"Нов файл от {author.Name}",
            MessageType.System => "Системно съобщение",
            MessageType.Emoji when text.Length <= 2 => $"Емотикон от {author.Name}",
            MessageType.Emoji => $"Емотикони от {author.Name}",
            _ => "Неизвестен тип съобщение"
        };

        Console.WriteLine($"  [Notification] {notification}");
        return message;
    }

    /// <summary>
    /// Връща всички съобщения
    /// </summary>
    public IReadOnlyList<Message> GetMessages() => _messages.AsReadOnly();

    #endregion

    #region Contact Management with Pattern Matching

    /// <summary>
    /// Добавя нов контакт - използва switch с when клауза
    /// </summary>
    public Contact AddContact(string name, ContactType type, string? phone = null, string? email = null)
    {
        var contact = new Contact(_nextContactId++, name, type)
        {
            Phone = phone,
            Email = email
        };

        // Switch с when клауза за валидация
        var validationResult = contact switch
        {
            { Type: ContactType.Blocked } => "Контактът е блокиран и няма да получава съобщения",
            { Type: ContactType.Work } when string.IsNullOrEmpty(email) => 
                "Внимание: Работен контакт без email",
            { Type: ContactType.Family } when string.IsNullOrEmpty(phone) => 
                "Внимание: Семеен контакт без телефон",
            { Name.Length: > 50 } => "Предупреждение: Много дълго име",
            { Name.Length: < 2 } => "Грешка: Името е твърде кратко",
            _ => "Контактът е добавен успешно"
        };

        Console.WriteLine($"  [Validation] {validationResult}");
        _contacts.Add(contact);
        return contact;
    }

    /// <summary>
    /// Връща всички контакти
    /// </summary>
    public IReadOnlyList<Contact> GetContacts() => _contacts.AsReadOnly();

    #endregion

    #region Statistics with Tuples

    /// <summary>
    /// Връща статистика като tuple:
    /// - Името на потребителя с най-много съобщения
    /// - Броят на тези съобщения
    /// - Текста на най-късото съобщение
    /// </summary>
    public (string UserWithMostMessages, int MessageCount, string ShortestMessageText) GetChatStatistics()
    {
        if (_users.Count == 0 || _messages.Count == 0)
        {
            return ("Няма потребители", 0, "Няма съобщения");
        }

        // Потребител с най-много съобщения
        var topUser = _users
            .OrderByDescending(u => u.MessageCount)
            .First();

        // Най-късото съобщение
        var shortestMessage = _messages
            .OrderBy(m => m.Length)
            .First();

        return (topUser.Name, topUser.MessageCount, shortestMessage.Text);
    }

    /// <summary>
    /// Разширена статистика с named tuple
    /// </summary>
    public (string TopUser, int TopUserMessages, string ShortestMessage, int TotalMessages, int TotalUsers) 
        GetExtendedStatistics()
    {
        var basicStats = GetChatStatistics();
        return (
            TopUser: basicStats.UserWithMostMessages,
            TopUserMessages: basicStats.MessageCount,
            ShortestMessage: basicStats.ShortestMessageText,
            TotalMessages: _messages.Count,
            TotalUsers: _users.Count
        );
    }

    #endregion

    #region C# 8.0 Features - Indices and Ranges

    /// <summary>
    /// Демонстрира индекси и диапазони (C# 8.0)
    /// </summary>
    public void DemonstrateIndicesAndRanges()
    {
        if (_messages.Count < 3)
        {
            Console.WriteLine("Нужни са поне 3 съобщения за демонстрацията.");
            return;
        }

        var messagesArray = _messages.ToArray();

        // ^ оператор - индекс от края
        var lastMessage = messagesArray[^1];
        Console.WriteLine($"  Последно съобщение (^1): {lastMessage}");

        var secondToLast = messagesArray[^2];
        Console.WriteLine($"  Предпоследно съобщение (^2): {secondToLast}");

        // Range оператор (..)
        var firstThree = messagesArray[0..3];
        Console.WriteLine($"  Първите 3 съобщения (0..3):");
        foreach (var msg in firstThree)
        {
            Console.WriteLine($"    - {msg}");
        }

        // Range от края
        var lastTwo = messagesArray[^2..];
        Console.WriteLine($"  Последните 2 съобщения (^2..):");
        foreach (var msg in lastTwo)
        {
            Console.WriteLine($"    - {msg}");
        }

        // Демонстрация с текст на съобщение
        if (messagesArray.Length > 0)
        {
            var sampleText = messagesArray[0].Text;
            if (sampleText.Length >= 4)
            {
                var quickBrownFox = sampleText[1..4];
                Console.WriteLine($"  Символи [1..4] от първото съобщение: \"{quickBrownFox}\"");
                
                Range phrase = 1..4;
                var samePhraseUsingRange = sampleText[phrase];
                Console.WriteLine($"  Същото с Range променлива: \"{samePhraseUsingRange}\"");
            }
        }
    }

    #endregion
}

