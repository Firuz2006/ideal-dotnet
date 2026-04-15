using IdealChat.Common;
using IdealChat.DTOs.Users;

namespace IdealChat.Services;

public interface IUserService
{
    Task<Result<UserResponse>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);
    Task<Result<UserResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Result<List<UserResponse>>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<UserResponse>> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<Result> SetOnlineStatusAsync(Guid id, bool isOnline, CancellationToken cancellationToken);
}
