using IdealChat.Common;
using IdealChat.DTOs.Messages;

namespace IdealChat.Services;

public interface IMessageService
{
    Task<Result<MessageResponse>> SendAsync(Guid conversationId, SendMessageRequest request, CancellationToken cancellationToken);
    Task<Result<MessageResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Result<List<MessageResponse>>> GetByConversationAsync(Guid conversationId, int page, int pageSize, CancellationToken cancellationToken);
    Task<Result<MessageResponse>> UpdateAsync(Guid id, Guid senderId, UpdateMessageRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(Guid id, Guid senderId, CancellationToken cancellationToken);
}
