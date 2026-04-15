using IdealChat.DTOs.Users;
using IdealChat.Enums;

namespace IdealChat.DTOs.Conversations;

public record ConversationResponse(
    Guid Id,
    string Title,
    ConversationType Type,
    DateTime CreatedAt,
    Guid CreatedById,
    List<ParticipantResponse> Participants,
    int UnreadCount,
    MessagePreviewResponse? LastMessage);

public record ParticipantResponse(
    Guid UserId,
    string Username,
    string DisplayName,
    ParticipantRole Role,
    DateTime JoinedAt);

public record MessagePreviewResponse(
    Guid Id,
    string SenderName,
    string Content,
    DateTime SentAt);
