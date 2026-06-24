namespace PQMS.Api.Models;

/// <summary>
/// Lifecycle states for a queue ticket.
/// </summary>
public enum QueueStatus
{
    Waiting = 0,
    Calling = 1,
    Serving = 2,
    Completed = 3,
    Skipped = 4
}
