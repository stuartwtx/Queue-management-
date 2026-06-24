using Microsoft.EntityFrameworkCore;
using PQMS.Api.Data;
using PQMS.Api.Dtos;
using PQMS.Api.Hubs;
using PQMS.Api.Models;
using Microsoft.AspNetCore.SignalR;

namespace PQMS.Api.Services;

public sealed class QueueService : IQueueService
{
    private readonly QueueDbContext _db;
    private readonly IHubContext<QueueHub> _hubContext;
    private readonly ILogger<QueueService> _logger;

    public QueueService(
        QueueDbContext db,
        IHubContext<QueueHub> hubContext,
        ILogger<QueueService> logger)
    {
        _db = db;
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task<QueueTicketResponse> IssueTicketAsync(
        IssueTicketRequest request,
        CancellationToken cancellationToken)
    {
        var departmentCode = NormalizeDepartmentCode(request.DepartmentCode);
        var queueNumber = await GenerateQueueNumberAsync(departmentCode, cancellationToken);

        var ticket = new PatientQueue
        {
            QueueNumber = queueNumber,
            DepartmentCode = departmentCode,
            CurrentStatus = QueueStatus.Waiting,
            ArrivalTimestamp = DateTime.UtcNow
        };

        _db.PatientQueues.Add(ticket);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Issued ticket {QueueNumber} for department {DepartmentCode}",
            ticket.QueueNumber,
            ticket.DepartmentCode);

        return QueueTicketResponse.FromEntity(ticket);
    }

    public async Task<QueueTicketResponse?> CallNextAsync(
        CallNextRequest request,
        CancellationToken cancellationToken)
    {
        var departmentCode = NormalizeDepartmentCode(request.DepartmentCode);

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var nextTicket = await _db.PatientQueues
            .Where(q => q.DepartmentCode == departmentCode && q.CurrentStatus == QueueStatus.Waiting)
            .OrderBy(q => q.ArrivalTimestamp)
            .ThenBy(q => q.QueueId)
            .FirstOrDefaultAsync(cancellationToken);

        if (nextTicket is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }

        var now = DateTime.UtcNow;

        nextTicket.CurrentStatus = QueueStatus.Calling;
        nextTicket.CounterNumber = request.CounterNumber;
        nextTicket.CallTimestamp = now;

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var calledEvent = new PatientCalledEvent
        {
            QueueNumber = nextTicket.QueueNumber,
            DepartmentCode = nextTicket.DepartmentCode,
            CounterNumber = request.CounterNumber,
            CalledAtUtc = now
        };

        await _hubContext.Clients.All.SendAsync(
            QueueHub.PatientCalledMethod,
            calledEvent,
            cancellationToken);

        _logger.LogInformation(
            "Called {QueueNumber} to counter {CounterNumber} in {DepartmentCode}",
            nextTicket.QueueNumber,
            request.CounterNumber,
            departmentCode);

        return QueueTicketResponse.FromEntity(nextTicket);
    }

    private async Task<string> GenerateQueueNumberAsync(
        string departmentCode,
        CancellationToken cancellationToken)
    {
        var todayStart = DateTime.UtcNow.Date;

        var countToday = await _db.PatientQueues
            .Where(q => q.DepartmentCode == departmentCode && q.ArrivalTimestamp >= todayStart)
            .CountAsync(cancellationToken);

        return $"{departmentCode}-{countToday + 1:D3}";
    }

    private static string NormalizeDepartmentCode(string departmentCode) =>
        departmentCode.Trim().ToUpperInvariant();
}
