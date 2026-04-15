using IdealChat.Common;
using IdealChat.DTOs.Conversations;

namespace IdealChat.Services;

public interface IConversationService
{
    Task<Result<ConversationResponse>> CreateAsync(CreateConversationRequest request, CancellationToken cancellationToken);
    Task<Result<ConversationResponse>> GetByIdAsync(Guid id, Guid requestingUserId, CancellationToken cancellationToken);
    Task<Result<List<ConversationResponse>>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<Result> AddParticipantAsync(Guid conversationId, AddParticipantRequest request, CancellationToken cancellationToken);
    Task<Result> RemoveParticipantAsync(Guid conversationId, Guid userId, CancellationToken cancellationToken);
    Task<Result> MarkAsReadAsync(Guid conversationId, Guid userId, CancellationToken cancellationToken);
}
