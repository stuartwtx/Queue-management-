namespace PQMS.Api.Dtos;

/// <summary>
/// Payload pushed to waiting-room displays via SignalR.
/// </summary>
public sealed class PatientCalledEvent
{
    public string QueueNumber { get; init; } = string.Empty;
    public string DepartmentCode { get; init; } = string.Empty;
    public int CounterNumber { get; init; }
    public bool IsPriority { get; init; }
    public DateTime CalledAtUtc { get; init; }
}
