using System.ComponentModel.DataAnnotations;

namespace IdealChat.DTOs.Users;

public record UpdateUserRequest(
    [StringLength(100, MinimumLength = 1)] string? DisplayName,
    string? AvatarUrl);
