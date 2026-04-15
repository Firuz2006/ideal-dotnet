using System.ComponentModel.DataAnnotations;

namespace IdealChat.DTOs.Messages;

public record UpdateMessageRequest(
    [StringLength(4000, MinimumLength = 1)] string Content);
