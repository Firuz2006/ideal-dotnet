using IdealChat.Enums;

namespace IdealChat.Entities;

public class Conversation
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public ConversationType Type { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedById { get; set; }

    public User CreatedBy { get; set; } = null!;
    public ICollection<ConversationParticipant> Participants { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}
