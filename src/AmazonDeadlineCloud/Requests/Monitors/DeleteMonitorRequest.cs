namespace AmazonDeadlineCloud.Requests.Monitors;

/// <summary>
/// The inputs of the DeleteMonitor operation.
/// </summary>
public sealed record DeleteMonitorRequest
{
    /// <summary>
    /// The unique identifier of the monitor to delete. This ID is returned by the CreateMonitor operation, and is included in the response to the GetMonitor operation.
    /// </summary>
    public required string MonitorId { get; init; }
}
