using IdealChat.Common;
using IdealChat.DTOs.Messages;
using IdealChat.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdealChat.Controllers;

[ApiController]
[Route("api/conversations/{conversationId:guid}/[controller]")]
public class MessagesController(IMessageService messageService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<MessageResponse>> Send(
        Guid conversationId, SendMessageRequest request, CancellationToken cancellationToken)
    {
        var result = await messageService.SendAsync(conversationId, request, cancellationToken);
        return result.ToActionResult(message =>
            CreatedAtAction(nameof(GetById), new { conversationId, id = message.Id }, message));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MessageResponse>> GetById(
        Guid conversationId, Guid id, CancellationToken cancellationToken)
    {
        var result = await messageService.GetByIdAsync(id, cancellationToken);
        return result.ToOkResult();
    }

    [HttpGet]
    public async Task<ActionResult<List<MessageResponse>>> GetByConversation(
        Guid conversationId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await messageService.GetByConversationAsync(
            conversationId, page, pageSize, cancellationToken);
        return result.ToOkResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MessageResponse>> Update(
        Guid conversationId, Guid id, [FromQuery] Guid senderId,
        UpdateMessageRequest request, CancellationToken cancellationToken)
    {
        var result = await messageService.UpdateAsync(id, senderId, request, cancellationToken);
        return result.ToOkResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid conversationId, Guid id, [FromQuery] Guid senderId, CancellationToken cancellationToken)
    {
        var result = await messageService.DeleteAsync(id, senderId, cancellationToken);
        return result.ToActionResult();
    }
}
