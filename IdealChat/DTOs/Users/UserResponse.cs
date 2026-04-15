namespace IdealChat.DTOs.Users;

public record UserResponse(
    Guid Id,
    string Username,
    string DisplayName,
    string Email,
    string? AvatarUrl,
    bool IsOnline,
    DateTime CreatedAt,
    DateTime LastSeenAt);
