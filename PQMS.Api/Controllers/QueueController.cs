using Microsoft.AspNetCore.Mvc;
using PQMS.Api.Dtos;
using PQMS.Api.Services;

namespace PQMS.Api.Controllers;

[ApiController]
[Route("api/queue")]
[Produces("application/json")]
public sealed class QueueController : ControllerBase
{
    private readonly IQueueService _queueService;

    public QueueController(IQueueService queueService)
    {
        _queueService = queueService;
    }

    /// <summary>
    /// Issues a new queue ticket for the requested department (kiosk check-in).
    /// </summary>
    /// <remarks>
    /// Example: POST /api/queue/issue with body { "departmentCode": "LAB" }
    /// Returns ticket such as LAB-005.
    /// </remarks>
    [HttpPost("issue")]
    [ProducesResponseType(typeof(QueueTicketResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<QueueTicketResponse>> IssueTicket(
        [FromBody] IssueTicketRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var ticket = await _queueService.IssueTicketAsync(request, cancellationToken);
        return CreatedAtAction(nameof(IssueTicket), new { id = ticket.QueueId }, ticket);
    }

    /// <summary>
    /// Calls the next waiting patient for a department and broadcasts to TV displays.
    /// </summary>
    /// <remarks>
    /// Example: POST /api/queue/next with body { "departmentCode": "LAB", "counterNumber": 3 }
    /// Returns 404 when no patients are waiting.
    /// </remarks>
    [HttpPost("next")]
    [ProducesResponseType(typeof(QueueTicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QueueTicketResponse>> CallNext(
        [FromBody] CallNextRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var ticket = await _queueService.CallNextAsync(request, cancellationToken);

        if (ticket is null)
        {
            return NotFound(new
            {
                message = $"No waiting patients in department '{request.DepartmentCode.ToUpperInvariant()}'."
            });
        }

        return Ok(ticket);
    }
}
