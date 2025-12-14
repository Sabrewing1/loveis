// Data/Models/UserProfile.cs
public class UserProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } // Связь с Identity
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
    public string Bio { get; set; }
    public string PhotoUrl { get; set; } = "default-avatar.png";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public List<UserInterest> UserInterests { get; set; } = new();
    public List<Message> SentMessages { get; set; }
    public List<Message> ReceivedMessages { get; set; }
}

// Data/Models/Interest.cs
public class Interest
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }

    public List<UserInterest> UserInterests { get; set; } = new();
}

// Data/Models/UserInterest.cs (связь многие-ко-многим)
public class UserInterest
{
    public int UserProfileId { get; set; }
    public UserProfile UserProfile { get; set; }

    public int InterestId { get; set; }
    public Interest Interest { get; set; }
}

// Data/Models/Message.cs
public class Message
{
    public int Id { get; set; }
    public string Content { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }

    // Отправитель
    public string SenderId { get; set; }
    public UserProfile Sender { get; set; }

    // Получатель
    public string ReceiverId { get; set; }
    public UserProfile Receiver { get; set; }
}
