using ChatRoom.Models;
using ChatRoom.Services;

namespace ChatRoom;

/// <summary>
/// Упражнение 4 по „Програмиране на C#"
/// Демонстрация на:
/// - C# tuples
/// - Switch pattern matching с when клаузи
/// - C# 8.0: Null-coalescing assignment (??=), Indices and Ranges
/// </summary>
class Program
{
    private static ChatRoomService _chatService = new();
    private static string? _currentUserName;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     Упражнение 4 - Чат Стая с C# 8.0 Features                ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        // Зареждане на примерни данни
        LoadSampleData();

        // Главно меню
        RunMainMenu();
    }

    /// <summary>
    /// Главно меню с switch pattern matching
    /// </summary>
    static void RunMainMenu()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n═══════════════════ МЕНЮ ═══════════════════");
            Console.WriteLine("1. Покажи всички потребители");
            Console.WriteLine("2. Покажи всички съобщения");
            Console.WriteLine("3. Добави ново съобщение");
            Console.WriteLine("4. Добави нов контакт");
            Console.WriteLine("5. Покажи статистика (Tuples)");
            Console.WriteLine("6. Демонстрация на Indices & Ranges");
            Console.WriteLine("7. Демонстрация на ??= оператор");
            Console.WriteLine("0. Изход");
            Console.Write("\nИзбор: ");

            var input = Console.ReadLine();

            // Switch pattern matching за меню
            running = input switch
            {
                "1" => ShowUsers(),
                "2" => ShowMessages(),
                "3" => AddNewMessage(),
                "4" => AddNewContact(),
                "5" => ShowStatistics(),
                "6" => DemonstrateIndicesAndRanges(),
                "7" => DemonstrateNullCoalescing(),
                "0" => ExitProgram(),
                null or "" => HandleEmptyInput(),
                var x when int.TryParse(x, out int num) && num > 7 => HandleInvalidNumber(num),
                _ => HandleUnknownInput(input)
            };
        }
    }

    #region Menu Actions

    static bool ShowUsers()
    {
        Console.WriteLine("\n--- Потребители ---");
        foreach (var user in _chatService.GetUsers())
        {
            Console.WriteLine($"  {user}");
        }
        return true;
    }

    static bool ShowMessages()
    {
        Console.WriteLine("\n--- Съобщения ---");
        foreach (var message in _chatService.GetMessages())
        {
            // Pattern matching за типа съобщение
            var prefix = message.Type switch
            {
                MessageType.System => "[SYS]",
                MessageType.Image => "[IMG]",
                MessageType.File => "[FILE]",
                MessageType.Emoji => "[😀]",
                _ => "[TXT]"
            };
            Console.WriteLine($"  {prefix} {message}");
        }
        return true;
    }

    static bool AddNewMessage()
    {
        Console.WriteLine("\n--- Добавяне на съобщение ---");
        
        Console.Write("Име на потребител: ");
        var userName = Console.ReadLine();
        
        var user = _chatService.FindUserByName(userName ?? "");
        
        // Pattern matching за проверка на потребител
        var result = user switch
        {
            null => "Потребителят не е намерен!",
            { MessageCount: > 100 } => "Потребителят е достигнал лимита на съобщения!",
            _ => null
        };

        if (result != null)
        {
            Console.WriteLine($"  {result}");
            return true;
        }

        Console.Write("Текст на съобщението: ");
        var text = Console.ReadLine() ?? "";

        Console.WriteLine("Тип (1-Text, 2-Image, 3-File, 4-System, 5-Emoji): ");
        var typeInput = Console.ReadLine();

        // Switch за тип съобщение с when
        var messageType = typeInput switch
        {
            "1" => MessageType.Text,
            "2" => MessageType.Image,
            "3" => MessageType.File,
            "4" => MessageType.System,
            "5" when text.Length <= 4 => MessageType.Emoji,
            "5" => MessageType.Text, // Дълъг текст не може да е emoji
            _ => MessageType.Text
        };

        _chatService.AddMessage(user!, text, messageType);
        return true;
    }

    static bool AddNewContact()
    {
        Console.WriteLine("\n--- Добавяне на контакт ---");
        
        Console.Write("Име: ");
        var name = Console.ReadLine() ?? "Unknown";

        Console.WriteLine("Тип (1-Friend, 2-Family, 3-Work, 4-Blocked): ");
        var typeInput = Console.ReadLine();

        // Switch с when клауза
        var contactType = typeInput switch
        {
            "1" => ContactType.Friend,
            "2" => ContactType.Family,
            "3" => ContactType.Work,
            "4" => ContactType.Blocked,
            var x when string.IsNullOrEmpty(x) => ContactType.Unknown,
            _ => ContactType.Friend
        };

        Console.Write("Email (или Enter за пропускане): ");
        var email = Console.ReadLine();
        
        Console.Write("Телефон (или Enter за пропускане): ");
        var phone = Console.ReadLine();

        // Null check с pattern matching
        email = email switch
        {
            "" or null => null,
            var e when !e.Contains('@') => null,
            var e => e
        };

        _chatService.AddContact(name, contactType, phone, email);
        return true;
    }

    static bool ShowStatistics()
    {
        Console.WriteLine("\n═══════════════ СТАТИСТИКА (Tuples) ═══════════════");
        
        // Декомпозиция на tuple - основна статистика
        var (userWithMostMessages, messageCount, shortestMessage) = _chatService.GetChatStatistics();
        
        Console.WriteLine("  Основна статистика:");
        Console.WriteLine($"    → Потребител с най-много съобщения: {userWithMostMessages}");
        Console.WriteLine($"    → Брой съобщения: {messageCount}");
        Console.WriteLine($"    → Най-късо съобщение: \"{shortestMessage}\"");

        // Разширена статистика - друг начин на декомпозиция
        var stats = _chatService.GetExtendedStatistics();
        
        Console.WriteLine("\n  Разширена статистика:");
        Console.WriteLine($"    → Топ потребител: {stats.TopUser} ({stats.TopUserMessages} съобщения)");
        Console.WriteLine($"    → Общо съобщения: {stats.TotalMessages}");
        Console.WriteLine($"    → Общо потребители: {stats.TotalUsers}");
        Console.WriteLine($"    → Най-късо съобщение: \"{stats.ShortestMessage}\"");

        return true;
    }

    static bool DemonstrateIndicesAndRanges()
    {
        Console.WriteLine("\n═══════════════ INDICES & RANGES (C# 8.0) ═══════════════");
        _chatService.DemonstrateIndicesAndRanges();

        // Допълнителна демонстрация с масив от думи
        Console.WriteLine("\n  Демонстрация с масив от думи:");
        string[] words = { "The", "quick", "brown", "fox", "jumps", "over", "the", "lazy", "dog" };

        // ^ - индекс от края
        Console.WriteLine($"    Последната дума е: \"{words[^1]}\"");
        
        // Range примери
        var quickBrownFox = words[1..4];
        Console.WriteLine($"    words[1..4]: [{string.Join(", ", quickBrownFox)}]");
        
        // Използване на Range като променлива
        Range phrase = 1..4;
        var sameResult = words[phrase];
        Console.WriteLine($"    Range phrase = 1..4; words[phrase]: [{string.Join(", ", sameResult)}]");

        return true;
    }

    static bool DemonstrateNullCoalescing()
    {
        Console.WriteLine("\n═══════════════ NULL-COALESCING ASSIGNMENT ??= ═══════════════");
        
        // Демонстрация на ??= оператор
        Console.WriteLine($"  Текущо име на потребител: {_currentUserName ?? "(не е зададено)"}");
        
        // ??= присвоява само ако стойността е null
        _currentUserName ??= "DefaultUser";
        Console.WriteLine($"  След _currentUserName ??= \"DefaultUser\": {_currentUserName}");
        
        // Опит за ново присвояване - няма да промени, защото вече не е null
        _currentUserName ??= "AnotherUser";
        Console.WriteLine($"  След _currentUserName ??= \"AnotherUser\": {_currentUserName}");
        
        // Пример с List
        List<string>? messages = null;
        Console.WriteLine($"\n  messages е null: {messages == null}");
        
        messages ??= new List<string>();
        messages.Add("Първо съобщение");
        Console.WriteLine($"  След messages ??= new List<string>() и добавяне:");
        Console.WriteLine($"    messages.Count = {messages.Count}");

        // Сравнение със стария начин
        Console.WriteLine("\n  Сравнение:");
        Console.WriteLine("    Стар начин: if (variable == null) variable = value;");
        Console.WriteLine("    Нов начин:  variable ??= value;");

        return true;
    }

    #endregion

    #region Menu Helpers with Pattern Matching

    static bool ExitProgram()
    {
        Console.WriteLine("\nДовиждане! 👋");
        return false;
    }

    static bool HandleEmptyInput()
    {
        Console.WriteLine("  Моля, въведете валидна опция.");
        return true;
    }

    static bool HandleInvalidNumber(int num)
    {
        Console.WriteLine($"  Опция {num} не съществува в менюто.");
        return true;
    }

    static bool HandleUnknownInput(string input)
    {
        // Pattern matching за различни невалидни входове
        var message = input switch
        {
            var s when s.Length > 10 => "Твърде дълъг вход!",
            var s when s.All(char.IsLetter) => "Въведете число, не текст!",
            _ => $"Невалидна опция: '{input}'"
        };
        Console.WriteLine($"  {message}");
        return true;
    }

    #endregion

    #region Sample Data

    static void LoadSampleData()
    {
        Console.WriteLine("Зареждане на примерни данни...\n");

        // Добавяне на потребители
        var ivan = _chatService.AddUser("Иван", "ivan@mail.bg");
        var maria = _chatService.AddUser("Мария", "maria@mail.bg");
        var petar = _chatService.AddUser("Петър", "petar@mail.bg");

        // Добавяне на съобщения
        _chatService.AddMessage(ivan, "Здравейте на всички!", MessageType.Text);
        _chatService.AddMessage(maria, "Привет!", MessageType.Text);
        _chatService.AddMessage(ivan, "Как сте днес?", MessageType.Text);
        _chatService.AddMessage(petar, "👍", MessageType.Emoji);
        _chatService.AddMessage(maria, "Ок", MessageType.Text);
        _chatService.AddMessage(ivan, "Изпращам файл...", MessageType.File);
        _chatService.AddMessage(maria, "Благодаря!", MessageType.Text);

        // Добавяне на контакти
        _chatService.AddContact("Георги", ContactType.Friend, "0888123456", "georgi@mail.bg");
        _chatService.AddContact("Мама", ContactType.Family, "0888654321");
        _chatService.AddContact("Шефа", ContactType.Work, null, "boss@company.bg");

        Console.WriteLine("\n✓ Примерните данни са заредени успешно!");
    }

    #endregion
}

