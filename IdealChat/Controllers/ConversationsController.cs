using IdealChat.Common;
using IdealChat.DTOs.Conversations;
using IdealChat.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdealChat.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversationsController(IConversationService conversationService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ConversationResponse>> Create(
        CreateConversationRequest request, CancellationToken cancellationToken)
    {
        var result = await conversationService.CreateAsync(request, cancellationToken);
        return result.ToActionResult(conversation =>
            CreatedAtAction(nameof(GetById), new { id = conversation.Id, userId = request.CreatedById }, conversation));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ConversationResponse>> GetById(
        Guid id, [FromQuery] Guid userId, CancellationToken cancellationToken)
    {
        var result = await conversationService.GetByIdAsync(id, userId, cancellationToken);
        return result.ToOkResult();
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<List<ConversationResponse>>> GetByUser(
        Guid userId, CancellationToken cancellationToken)
    {
        var result = await conversationService.GetByUserIdAsync(userId, cancellationToken);
        return result.ToOkResult();
    }

    [HttpPost("{id:guid}/participants")]
    public async Task<IActionResult> AddParticipant(
        Guid id, AddParticipantRequest request, CancellationToken cancellationToken)
    {
        var result = await conversationService.AddParticipantAsync(id, request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}/participants/{userId:guid}")]
    public async Task<IActionResult> RemoveParticipant(
        Guid id, Guid userId, CancellationToken cancellationToken)
    {
        var result = await conversationService.RemoveParticipantAsync(id, userId, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(
        Guid id, [FromQuery] Guid userId, CancellationToken cancellationToken)
    {
        var result = await conversationService.MarkAsReadAsync(id, userId, cancellationToken);
        return result.ToActionResult();
    }
}
