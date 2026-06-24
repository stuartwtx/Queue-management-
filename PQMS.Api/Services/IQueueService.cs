using PQMS.Api.Dtos;

namespace PQMS.Api.Services;

public interface IQueueService
{
    Task<QueueTicketResponse> IssueTicketAsync(IssueTicketRequest request, CancellationToken cancellationToken);
    Task<QueueTicketResponse?> CallNextAsync(CallNextRequest request, CancellationToken cancellationToken);
}
