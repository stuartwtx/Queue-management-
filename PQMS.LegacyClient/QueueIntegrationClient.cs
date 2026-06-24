using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace PQMS.LegacyClient;

/// <summary>
/// Drop-in helper for the 2010 JCRC desktop app. Calls the isolated PQMS API
/// on a background thread so the WinForms/WPF UI never blocks.
/// </summary>
public sealed class QueueIntegrationClient : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public QueueIntegrationClient(string baseUrl, HttpMessageHandler? handler = null)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _httpClient = handler is null ? new HttpClient() : new HttpClient(handler);
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
    }

    /// <summary>
    /// Calls the next waiting patient. Safe to invoke from a UI button click handler.
    /// </summary>
    public async Task<QueueTicketResult> CallNextPatientAsync(
        string departmentCode,
        int counterNumber,
        CancellationToken cancellationToken = default)
    {
        var payload = new { departmentCode, counterNumber };

        using var response = await _httpClient
            .PostAsJsonAsync($"{_baseUrl}/api/queue/next", payload, cancellationToken)
            .ConfigureAwait(false);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return QueueTicketResult.Empty();
        }

        response.EnsureSuccessStatusCode();

        var ticket = await response.Content
            .ReadFromJsonAsync<QueueTicketDto>(JsonOptions, cancellationToken)
            .ConfigureAwait(false);

        if (ticket is null)
        {
            return QueueTicketResult.Empty();
        }

        return new QueueTicketResult
        {
            HasPatient = true,
            QueueNumber = ticket.QueueNumber,
            CounterNumber = ticket.CounterNumber ?? 0
        };
    }

    public void Dispose() => _httpClient.Dispose();

    private sealed class QueueTicketDto
    {
        public int QueueId { get; init; }
        public string QueueNumber { get; init; } = string.Empty;
        public string DepartmentCode { get; init; } = string.Empty;
        public int? CounterNumber { get; init; }
        public int CurrentStatus { get; init; }
    }
}

public readonly struct QueueTicketResult
{
    public bool HasPatient { get; init; }
    public string QueueNumber { get; init; }
    public int CounterNumber { get; init; }

    public static QueueTicketResult Empty() => new()
    {
        HasPatient = false,
        QueueNumber = string.Empty,
        CounterNumber = 0
    };
}

/// <summary>
/// Example WinForms button handler — wire this to "Call Next Patient".
/// </summary>
public static class QueueButtonHandlerExample
{
    public static async Task OnCallNextClicked(
        QueueIntegrationClient client,
        string departmentCode,
        int counterNumber,
        Action<string> showMessageOnUiThread)
    {
        try
        {
            var result = await client
                .CallNextPatientAsync(departmentCode, counterNumber)
                .ConfigureAwait(false);

            var message = result.HasPatient
                ? $"Now calling {result.QueueNumber} to counter {result.CounterNumber}."
                : "No patients waiting in queue.";

            showMessageOnUiThread(message);
        }
        catch (Exception ex)
        {
            showMessageOnUiThread($"Queue service unavailable: {ex.Message}");
        }
    }
}
