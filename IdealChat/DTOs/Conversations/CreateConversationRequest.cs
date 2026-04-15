using System.ComponentModel.DataAnnotations;
using IdealChat.Enums;

namespace IdealChat.DTOs.Conversations;

public record CreateConversationRequest(
    [StringLength(200, MinimumLength = 1)] string Title,
    ConversationType Type,
    Guid CreatedById,
    List<Guid> ParticipantIds);
