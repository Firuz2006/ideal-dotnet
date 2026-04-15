using IdealChat.Common;
using IdealChat.Data;
using IdealChat.DTOs.Conversations;
using IdealChat.Entities;
using IdealChat.Enums;
using IdealChat.Logging;
using Microsoft.EntityFrameworkCore;

namespace IdealChat.Services;

public class ConversationService(AppDbContext db, ILogger<ConversationService> logger) : IConversationService
{
    public async Task<Result<ConversationResponse>> CreateAsync(CreateConversationRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Users.AnyAsync(u => u.Id == request.CreatedById, cancellationToken))
            return Result.Failure<ConversationResponse>(new NotFoundError(nameof(User), request.CreatedById));

        var allParticipantIds = request.ParticipantIds
            .Append(request.CreatedById)
            .Distinct()
            .ToList();

        var existingUserIds = await db.Users
            .Where(u => allParticipantIds.Contains(u.Id))
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        var missingUser = allParticipantIds.FirstOrDefault(id => !existingUserIds.Contains(id));
        if (missingUser != Guid.Empty)
            return Result.Failure<ConversationResponse>(new NotFoundError(nameof(User), missingUser));

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Type = request.Type,
            CreatedById = request.CreatedById
        };

        db.Conversations.Add(conversation);

        foreach (var participantId in allParticipantIds)
        {
            db.ConversationParticipants.Add(new ConversationParticipant
            {
                ConversationId = conversation.Id,
                UserId = participantId,
                Role = participantId == request.CreatedById ? ParticipantRole.Owner : ParticipantRole.Member
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        logger.ConversationCreated(conversation.Id, request.CreatedById, allParticipantIds.Count);
        return await GetByIdAsync(conversation.Id, request.CreatedById, cancellationToken);
    }

    public async Task<Result<ConversationResponse>> GetByIdAsync(Guid id, Guid requestingUserId, CancellationToken cancellationToken)
    {
        // Project conversation with participants in a single query
        var conversationData = await db.Conversations
            .Where(c => c.Id == id)
            .Select(c => new
            {
                c.Id,
                c.Title,
                c.Type,
                c.CreatedAt,
                c.CreatedById,
                Participants = c.Participants.Select(p => new ParticipantResponse(
                    p.UserId, p.User.Username, p.User.DisplayName, p.Role, p.JoinedAt)).ToList(),
                LastMessage = c.Messages
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => new MessagePreviewResponse(
                        m.Id, m.Sender.DisplayName,
                        m.Content.Length > 100 ? m.Content.Substring(0, 100) + "..." : m.Content,
                        m.SentAt))
                    .FirstOrDefault(),
                RequestorLastReadAt = c.Participants
                    .Where(p => p.UserId == requestingUserId)
                    .Select(p => p.LastReadAt)
                    .FirstOrDefault(),
                IsParticipant = c.Participants.Any(p => p.UserId == requestingUserId)
            })
            .AsSplitQuery()
            .FirstOrDefaultAsync(cancellationToken);

        if (conversationData is null)
            return Result.Failure<ConversationResponse>(new NotFoundError(nameof(Conversation), id));

        var unreadCount = 0;
        if (conversationData.IsParticipant)
        {
            var unreadQuery = db.Messages
                .Where(m => m.ConversationId == id);

            if (conversationData.RequestorLastReadAt is not null)
                unreadQuery = unreadQuery.Where(m => m.SentAt > conversationData.RequestorLastReadAt);

            unreadCount = await unreadQuery.CountAsync(cancellationToken);
        }

        return Result.Success(new ConversationResponse(
            conversationData.Id,
            conversationData.Title,
            conversationData.Type,
            conversationData.CreatedAt,
            conversationData.CreatedById,
            conversationData.Participants,
            unreadCount,
            conversationData.LastMessage));
    }

    public async Task<Result<List<ConversationResponse>>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (!await db.Users.AnyAsync(u => u.Id == userId, cancellationToken))
            return Result.Failure<List<ConversationResponse>>(new NotFoundError(nameof(User), userId));

        var conversationIds = await db.ConversationParticipants
            .Where(cp => cp.UserId == userId)
            .Select(cp => cp.ConversationId)
            .ToListAsync(cancellationToken);

        var conversations = new List<ConversationResponse>();
        foreach (var conversationId in conversationIds)
        {
            var result = await GetByIdAsync(conversationId, userId, cancellationToken);
            if (result.IsSuccess)
                conversations.Add(result.Value);
        }

        return Result.Success(conversations);
    }

    public async Task<Result> AddParticipantAsync(Guid conversationId, AddParticipantRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Conversations.AnyAsync(c => c.Id == conversationId, cancellationToken))
            return Result.Failure(new NotFoundError(nameof(Conversation), conversationId));

        if (!await db.Users.AnyAsync(u => u.Id == request.UserId, cancellationToken))
            return Result.Failure(new NotFoundError(nameof(User), request.UserId));

        if (await db.ConversationParticipants.AnyAsync(
                cp => cp.ConversationId == conversationId && cp.UserId == request.UserId, cancellationToken))
            return Result.Failure(new ConflictError("User is already a participant in this conversation."));

        db.ConversationParticipants.Add(new ConversationParticipant
        {
            ConversationId = conversationId,
            UserId = request.UserId,
            Role = request.Role
        });

        await db.SaveChangesAsync(cancellationToken);
        logger.ParticipantAdded(request.UserId, conversationId);
        return Result.Success();
    }

    public async Task<Result> RemoveParticipantAsync(Guid conversationId, Guid userId, CancellationToken cancellationToken)
    {
        var participant = await db.ConversationParticipants
            .FirstOrDefaultAsync(cp => cp.ConversationId == conversationId && cp.UserId == userId, cancellationToken);

        if (participant is null)
            return Result.Failure(new NotFoundError("ConversationParticipant", $"{conversationId}/{userId}"));

        if (participant.Role == ParticipantRole.Owner)
            return Result.Failure(new ForbiddenError("Cannot remove the owner from a conversation."));

        db.ConversationParticipants.Remove(participant);
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> MarkAsReadAsync(Guid conversationId, Guid userId, CancellationToken cancellationToken)
    {
        var participant = await db.ConversationParticipants
            .FirstOrDefaultAsync(cp => cp.ConversationId == conversationId && cp.UserId == userId, cancellationToken);

        if (participant is null)
            return Result.Failure(new NotFoundError("ConversationParticipant", $"{conversationId}/{userId}"));

        participant.LastReadAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
