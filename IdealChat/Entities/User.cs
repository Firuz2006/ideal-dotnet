using IdealChat.Enums;

namespace IdealChat.Entities;

public class User
{
    public Guid Id { get; set; }
    public required string Username { get; set; }
    public required string DisplayName { get; set; }
    public required string Email { get; set; }
    public string? AvatarUrl { get; set; }
    public bool IsOnline { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastSeenAt { get; set; }

    public ICollection<ConversationParticipant> Participations { get; set; } = [];
    public ICollection<Message> SentMessages { get; set; } = [];
    public ICollection<Conversation> CreatedConversations { get; set; } = [];
}
