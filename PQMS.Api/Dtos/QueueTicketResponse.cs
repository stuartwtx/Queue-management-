using PQMS.Api.Models;

namespace PQMS.Api.Dtos;

public sealed class QueueTicketResponse
{
    public int QueueId { get; init; }
    public string QueueNumber { get; init; } = string.Empty;
    public string DepartmentCode { get; init; } = string.Empty;
    public int? CounterNumber { get; init; }
    public QueueStatus CurrentStatus { get; init; }
    public bool IsPriority { get; init; }
    public DateTime ArrivalTimestamp { get; init; }
    public DateTime? CallTimestamp { get; init; }

    public static QueueTicketResponse FromEntity(PatientQueue ticket) => new()
    {
        QueueId = ticket.QueueId,
        QueueNumber = ticket.QueueNumber,
        DepartmentCode = ticket.DepartmentCode,
        CounterNumber = ticket.CounterNumber,
        CurrentStatus = ticket.CurrentStatus,
        IsPriority = ticket.IsPriority,
        ArrivalTimestamp = ticket.ArrivalTimestamp,
        CallTimestamp = ticket.CallTimestamp
    };
}
