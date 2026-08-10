using Microsoft.AspNetCore.Mvc;
using SchoolERP.Application.Accounting.Commands.JournalEntry;
using SchoolERP.Application.Accounting.Handlers.JournalEntry;
using System;
using System.Threading.Tasks;

namespace SchoolERP.Api.Controllers.Accounting;

[ApiController]
[Route("api/accounting/journal-entries")]
public class JournalEntriesController : ControllerBase
{
    private readonly CreateJournalEntryCommandHandler _createHandler;
    private readonly ValidateJournalEntryCommandHandler _validateHandler;
    private readonly PostJournalEntryCommandHandler _postHandler;
    private readonly ReverseJournalEntryCommandHandler _reverseHandler;

    public JournalEntriesController(
        CreateJournalEntryCommandHandler createHandler,
        ValidateJournalEntryCommandHandler validateHandler,
        PostJournalEntryCommandHandler postHandler,
        ReverseJournalEntryCommandHandler reverseHandler)
    {
        _createHandler = createHandler;
        _validateHandler = validateHandler;
        _postHandler = postHandler;
        _reverseHandler = reverseHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJournalEntryCommand command)
    {
        var id = await _createHandler.HandleAsync(command);
        return Ok(new { JournalEntryId = id });
    }

    [HttpPost("{id}/validate")]
    public async Task<IActionResult> Validate(Guid id)
    {
        var command = new ValidateJournalEntryCommand { JournalEntryId = id };
        await _validateHandler.HandleAsync(command);
        return Ok(new { Message = "Journal entry validated successfully." });
    }

    [HttpPost("{id}/post")]
    public async Task<IActionResult> Post(Guid id, [FromBody] PostRequest request)
    {
        var command = new PostJournalEntryCommand
        {
            JournalEntryId = id,
            UserId = request.UserId
        };
        await _postHandler.HandleAsync(command);
        return Ok(new { Message = "Journal entry posted successfully." });
    }

    [HttpPost("{id}/reverse")]
    public async Task<IActionResult> Reverse(Guid id, [FromBody] ReverseRequest request)
    {
        var command = new ReverseJournalEntryCommand
        {
            OriginalJournalEntryId = id,
            Description = request.Description,
            UserId = request.UserId
        };
        var reversalId = await _reverseHandler.HandleAsync(command);
        return Ok(new { Message = "Journal entry reversed successfully.", ReversalJournalEntryId = reversalId });
    }
}

public class PostRequest
{
    public string UserId { get; set; } = null!;
}

public class ReverseRequest
{
    public string Description { get; set; } = null!;
    public string UserId { get; set; } = null!;
}
