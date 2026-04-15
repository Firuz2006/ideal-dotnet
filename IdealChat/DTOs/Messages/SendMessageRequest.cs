using System.ComponentModel.DataAnnotations;
using IdealChat.Enums;

namespace IdealChat.DTOs.Messages;

public record SendMessageRequest(
    Guid SenderId,
    [StringLength(4000, MinimumLength = 1)] string Content,
    MessageType Type = MessageType.Text,
    Guid? ReplyToMessageId = null);
