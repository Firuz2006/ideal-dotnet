namespace IdealChat.Logging;

public static partial class LogMessages
{
    [LoggerMessage(Level = LogLevel.Information, Message = "User {UserId} created with username {Username}")]
    public static partial void UserCreated(this ILogger logger, Guid userId, string username);

    [LoggerMessage(Level = LogLevel.Information, Message = "User {UserId} updated")]
    public static partial void UserUpdated(this ILogger logger, Guid userId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Conversation {ConversationId} created by {UserId} with {ParticipantCount} participants")]
    public static partial void ConversationCreated(this ILogger logger, Guid conversationId, Guid userId, int participantCount);

    [LoggerMessage(Level = LogLevel.Information, Message = "Participant {UserId} added to conversation {ConversationId}")]
    public static partial void ParticipantAdded(this ILogger logger, Guid userId, Guid conversationId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Message {MessageId} sent to conversation {ConversationId} by {SenderId}")]
    public static partial void MessageSent(this ILogger logger, Guid messageId, Guid conversationId, Guid senderId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Message {MessageId} edited by {SenderId}")]
    public static partial void MessageEdited(this ILogger logger, Guid messageId, Guid senderId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Message {MessageId} soft-deleted by {SenderId}")]
    public static partial void MessageDeleted(this ILogger logger, Guid messageId, Guid senderId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Unauthorized edit attempt on message {MessageId} by {UserId}")]
    public static partial void UnauthorizedEditAttempt(this ILogger logger, Guid messageId, Guid userId);
}
