using System.ComponentModel.DataAnnotations;

namespace IdealChat.DTOs.Users;

public record CreateUserRequest(
    [StringLength(50, MinimumLength = 3)] string Username,
    [StringLength(100, MinimumLength = 1)] string DisplayName,
    [EmailAddress] [StringLength(256)] string Email,
    string? AvatarUrl);
