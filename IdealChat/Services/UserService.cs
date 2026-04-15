using IdealChat.Common;
using IdealChat.Data;
using IdealChat.DTOs.Users;
using IdealChat.Entities;
using IdealChat.Logging;
using Microsoft.EntityFrameworkCore;

namespace IdealChat.Services;

public class UserService(AppDbContext db, ILogger<UserService> logger) : IUserService
{
    public async Task<Result<UserResponse>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        if (await db.Users.AnyAsync(u => u.Username == request.Username, cancellationToken))
            return Result.Failure<UserResponse>(new ConflictError($"Username '{request.Username}' is already taken."));

        if (await db.Users.AnyAsync(u => u.Email == request.Email, cancellationToken))
            return Result.Failure<UserResponse>(new ConflictError($"Email '{request.Email}' is already registered."));

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            DisplayName = request.DisplayName,
            Email = request.Email,
            AvatarUrl = request.AvatarUrl
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        logger.UserCreated(user.Id, user.Username);
        return Result.Success(ToResponse(user));
    }

    public async Task<Result<UserResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await db.Users
            .Where(u => u.Id == id)
            .Select(u => new UserResponse(
                u.Id, u.Username, u.DisplayName, u.Email,
                u.AvatarUrl, u.IsOnline, u.CreatedAt, u.LastSeenAt))
            .FirstOrDefaultAsync(cancellationToken);

        return response is not null
            ? Result.Success(response)
            : Result.Failure<UserResponse>(new NotFoundError(nameof(User), id));
    }

    public async Task<Result<List<UserResponse>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var users = await db.Users
            .OrderBy(u => u.Username)
            .Select(u => new UserResponse(
                u.Id, u.Username, u.DisplayName, u.Email,
                u.AvatarUrl, u.IsOnline, u.CreatedAt, u.LastSeenAt))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Result.Success(users);
    }

    public async Task<Result<UserResponse>> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users.FindAsync([id], cancellationToken);
        if (user is null)
            return Result.Failure<UserResponse>(new NotFoundError(nameof(User), id));

        if (request.DisplayName is not null)
            user.DisplayName = request.DisplayName;

        if (request.AvatarUrl is not null)
            user.AvatarUrl = request.AvatarUrl;

        await db.SaveChangesAsync(cancellationToken);

        logger.UserUpdated(user.Id);
        return Result.Success(ToResponse(user));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await db.Users.FindAsync([id], cancellationToken);
        if (user is null)
            return Result.Failure(new NotFoundError(nameof(User), id));

        db.Users.Remove(user);
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> SetOnlineStatusAsync(Guid id, bool isOnline, CancellationToken cancellationToken)
    {
        var user = await db.Users.FindAsync([id], cancellationToken);
        if (user is null)
            return Result.Failure(new NotFoundError(nameof(User), id));

        user.IsOnline = isOnline;
        user.LastSeenAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static UserResponse ToResponse(User user) => new(
        user.Id, user.Username, user.DisplayName, user.Email,
        user.AvatarUrl, user.IsOnline, user.CreatedAt, user.LastSeenAt);
}
