using Microsoft.AspNetCore.SignalR;

namespace PQMS.Api.Hubs;

public sealed class QueueHub : Hub
{
    public const string PatientCalledMethod = "PatientCalled";
}
