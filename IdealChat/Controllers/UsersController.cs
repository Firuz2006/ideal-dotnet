using IdealChat.Common;
using IdealChat.DTOs.Users;
using IdealChat.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdealChat.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(
        CreateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await userService.CreateAsync(request, cancellationToken);
        return result.ToActionResult(user =>
            CreatedAtAction(nameof(GetById), new { id = user.Id }, user));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetById(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await userService.GetByIdAsync(id, cancellationToken);
        return result.ToOkResult();
    }

    [HttpGet]
    public async Task<ActionResult<List<UserResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await userService.GetAllAsync(cancellationToken);
        return result.ToOkResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserResponse>> Update(
        Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await userService.UpdateAsync(id, request, cancellationToken);
        return result.ToOkResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await userService.DeleteAsync(id, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPatch("{id:guid}/online")]
    public async Task<IActionResult> SetOnlineStatus(
        Guid id, [FromQuery] bool isOnline, CancellationToken cancellationToken)
    {
        var result = await userService.SetOnlineStatusAsync(id, isOnline, cancellationToken);
        return result.ToActionResult();
    }
}
