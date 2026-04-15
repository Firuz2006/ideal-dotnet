using IdealChat.Enums;

namespace IdealChat.DTOs.Messages;

public record MessageResponse(
    Guid Id,
    Guid ConversationId,
    Guid SenderId,
    string SenderName,
    string Content,
    MessageType Type,
    DateTime SentAt,
    DateTime? EditedAt,
    bool IsDeleted,
    Guid? ReplyToMessageId,
    string? ReplyToContent);
