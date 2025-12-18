# Упражнение 4 - Чат Стая (C# 8.0 Features)

Упражнение 4 по „Програмиране на C#", ФКСТ, КС

## 📋 Описание

Конзолно приложение за чат стая, демонстриращо модерни C# функционалности:

- **C# Tuples** - връщане на множество стойности от метод
- **Switch Pattern Matching** - с `when` клаузи
- **C# 8.0 Features**:
  - Null-coalescing assignment (`??=`)
  - Indices and Ranges (`^1`, `1..4`)
  - Conditional ref expressions

## 🏗️ Структура на проекта

```
ChatRoom/
├── Models/
│   ├── User.cs          # Потребител
│   ├── Message.cs       # Съобщение + MessageType enum
│   └── Contact.cs       # Контакт + ContactType enum
├── Services/
│   └── ChatRoomService.cs  # Бизнес логика
├── Program.cs           # Входна точка с меню
└── ChatRoom.csproj      # Конфигурация
```

## ✨ Демонстрирани функционалности

### 1. C# Tuples
```csharp
// Метод връщащ tuple
public (string UserWithMostMessages, int MessageCount, string ShortestMessageText) GetChatStatistics()

// Декомпозиция
var (user, count, text) = chatService.GetChatStatistics();
```

### 2. Switch Pattern Matching с `when`
```csharp
var result = contact switch
{
    { Type: ContactType.Blocked } => "Контактът е блокиран",
    { Type: ContactType.Work } when string.IsNullOrEmpty(email) => "Работен контакт без email",
    { Name.Length: > 50 } => "Много дълго име",
    _ => "OK"
};
```

### 3. Indices and Ranges (C# 8.0)
```csharp
string[] words = { "The", "quick", "brown", "fox" };
var lastWord = words[^1];           // "fox"
var quickBrownFox = words[1..4];    // ["quick", "brown", "fox"]
Range phrase = 1..4;
var same = words[phrase];
```

### 4. Null-coalescing Assignment (C# 8.0)
```csharp
// Присвоява само ако е null
_currentUserName ??= "DefaultUser";

// Еквивалентно на:
if (_currentUserName == null)
    _currentUserName = "DefaultUser";
```

## 🚀 Стартиране

```bash
dotnet run
```

## 📚 Ресурси

- [C# Tuples](https://docs.microsoft.com/en-us/dotnet/csharp/tuples)
- [Pattern Matching](https://docs.microsoft.com/en-us/dotnet/csharp/pattern-matching)
- [What's new in C# 8.0](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-8)
- [Indices and Ranges](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-8#indices-and-ranges)

## 📝 Изисквания

- .NET 8.0 SDK или по-нова версия

