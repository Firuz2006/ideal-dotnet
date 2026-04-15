using IdealChat.Common;
using IdealChat.Data;
using IdealChat.DTOs.Messages;
using IdealChat.Entities;
using IdealChat.Logging;
using Microsoft.EntityFrameworkCore;

namespace IdealChat.Services;

public class MessageService(AppDbContext db, ILogger<MessageService> logger) : IMessageService
{
    public async Task<Result<MessageResponse>> SendAsync(Guid conversationId, SendMessageRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Conversations.AnyAsync(c => c.Id == conversationId, cancellationToken))
            return Result.Failure<MessageResponse>(new NotFoundError(nameof(Conversation), conversationId));

        if (!await db.ConversationParticipants.AnyAsync(
                cp => cp.ConversationId == conversationId && cp.UserId == request.SenderId, cancellationToken))
            return Result.Failure<MessageResponse>(new ForbiddenError("User is not a participant in this conversation."));

        if (request.ReplyToMessageId is not null)
        {
            if (!await db.Messages.AnyAsync(
                    m => m.Id == request.ReplyToMessageId && m.ConversationId == conversationId, cancellationToken))
                return Result.Failure<MessageResponse>(new NotFoundError(nameof(Message), request.ReplyToMessageId));
        }

        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversationId,
            SenderId = request.SenderId,
            Content = request.Content,
            Type = request.Type,
            ReplyToMessageId = request.ReplyToMessageId
        };

        db.Messages.Add(message);
        await db.SaveChangesAsync(cancellationToken);

        logger.MessageSent(message.Id, conversationId, request.SenderId);
        return await GetByIdAsync(message.Id, cancellationToken);
    }

    public async Task<Result<MessageResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        // EF Core projection — no entity materialization
        var response = await db.Messages
            .Where(m => m.Id == id)
            .Select(m => new MessageResponse(
                m.Id, m.ConversationId, m.SenderId, m.Sender.DisplayName,
                m.Content, m.Type, m.SentAt, m.EditedAt, m.IsDeleted,
                m.ReplyToMessageId, m.ReplyToMessage != null ? m.ReplyToMessage.Content : null))
            .FirstOrDefaultAsync(cancellationToken);

        return response is not null
            ? Result.Success(response)
            : Result.Failure<MessageResponse>(new NotFoundError(nameof(Message), id));
    }

    public async Task<Result<List<MessageResponse>>> GetByConversationAsync(
        Guid conversationId, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (!await db.Conversations.AnyAsync(c => c.Id == conversationId, cancellationToken))
            return Result.Failure<List<MessageResponse>>(new NotFoundError(nameof(Conversation), conversationId));

        // Projection with pagination — global query filter excludes soft-deleted
        var messages = await db.Messages
            .Where(m => m.ConversationId == conversationId)
            .OrderByDescending(m => m.SentAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new MessageResponse(
                m.Id, m.ConversationId, m.SenderId, m.Sender.DisplayName,
                m.Content, m.Type, m.SentAt, m.EditedAt, m.IsDeleted,
                m.ReplyToMessageId, m.ReplyToMessage != null ? m.ReplyToMessage.Content : null))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Result.Success(messages);
    }

    public async Task<Result<MessageResponse>> UpdateAsync(
        Guid id, Guid senderId, UpdateMessageRequest request, CancellationToken cancellationToken)
    {
        var message = await db.Messages.FindAsync([id], cancellationToken);
        if (message is null)
            return Result.Failure<MessageResponse>(new NotFoundError(nameof(Message), id));

        if (message.SenderId != senderId)
        {
            logger.UnauthorizedEditAttempt(id, senderId);
            return Result.Failure<MessageResponse>(new ForbiddenError("You can only edit your own messages."));
        }

        message.Content = request.Content;
        message.EditedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        logger.MessageEdited(message.Id, senderId);
        return await GetByIdAsync(message.Id, cancellationToken);
    }

    public async Task<Result> DeleteAsync(Guid id, Guid senderId, CancellationToken cancellationToken)
    {
        var message = await db.Messages.FindAsync([id], cancellationToken);
        if (message is null)
            return Result.Failure(new NotFoundError(nameof(Message), id));

        if (message.SenderId != senderId)
        {
            logger.UnauthorizedEditAttempt(id, senderId);
            return Result.Failure(new ForbiddenError("You can only delete your own messages."));
        }

        message.IsDeleted = true;
        message.Content = "[Message deleted]";
        message.EditedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        logger.MessageDeleted(message.Id, senderId);
        return Result.Success();
    }
}
