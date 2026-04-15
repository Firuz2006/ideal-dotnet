using IdealChat.Enums;

namespace IdealChat.DTOs.Conversations;

public record AddParticipantRequest(
    Guid UserId,
    ParticipantRole Role = ParticipantRole.Member);
